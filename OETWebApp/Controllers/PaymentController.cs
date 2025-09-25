using iTextSharp.text.pdf;
using iTextSharp.text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OETWebApp.DbContext;
using OETWebApp.Models;
using QRCoder;
using System.Reflection.Metadata;
using static System.Net.Mime.MediaTypeNames;




namespace OETWebApp.Controllers
{
    public class PaymentController : Controller
    {
        private const string CartSessionKey = "CartSession";

        // View cart
        public IActionResult Cart()
        {
            var cart = GetCart();
            return View(cart);
        }

        public IActionResult QRCodeView()
        {
          

            return View();
        }



        // Add product to cart
        [HttpPost]
        public IActionResult Add(int id, string name, decimal price, string imageUrl)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                var sessionUser = HttpContext.Session.GetString("userObject");
                if (sessionUser != null)
                {
                    var cart = GetCart();
                    var item = cart.FirstOrDefault(c => c.ProductId == id);

                    if (item == null)
                    {
                        cart.Add(new CartItem
                        {
                            ProductId = id,
                            ProductName = name,
                            Price = price,
                            Quantity = 1,
                            ImageUrl = imageUrl
                        });
                    }
                    else
                    {
                        item.Quantity++;
                    }

                    SaveCart(cart);
                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "Session is expired.";
                    operationRef.errorShow = "Please re login to continue. Thank you.";
                }


            }
            catch (Exception ex)
            {
                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
            }


            return Json(operationRef);


        }

        // Update quantity
        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null && quantity > 0)
            {
                item.Quantity = quantity;
                SaveCart(cart);
            }
            return RedirectToAction("Cart");
        }

        // Remove product
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
                //Generate();
            }
            return RedirectToAction("Cart");
        }


        public IActionResult RemoveMethod(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
                //Generate();
            }
            //return RedirectToAction("Cart");
            return RedirectToAction("QRCodeView", "Payment");
        }

        // Helpers
        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            return cartJson == null ? new List<CartItem>() :
                JsonConvert.DeserializeObject<List<CartItem>>(cartJson)!;
        }

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }



        [HttpPost]
        public IActionResult InsertToPayment(List<ItemDto> tableData)
        {

            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                var sessionUser = HttpContext.Session.GetString("userObject");

                if (sessionUser != null)
                {
                    QueryAccess queryAccess = new QueryAccess();
                    var userObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(sessionUser);
                    List<string> selledIdList = new List<string>();

                    foreach (var item in tableData)
                    {
                        // Example: save each item
                        Console.WriteLine($"Saving: {item.Price} - {item.Quantity}");
                        string eventId = "1";
                        OperationRef insertEventResult = queryAccess.InsertBuyingTicketData(item.ProductId.ToString(), item.Price, item.Quantity.ToString(), userObject["username"], userObject["callingName"]);
                        List<Dictionary<string, string>> selledList = (List<Dictionary<string, string>>)insertEventResult.dataStack;
                        if (insertEventResult.isOperated)
                        {
                            OperationRef updateEventTicketResult = queryAccess.UpdateBuyingTicketCountData(item.ProductId.ToString(), item.Price, item.Quantity.ToString(), userObject["username"], userObject["callingName"]);
                            if (updateEventTicketResult.isOperated)
                            {
                                RemoveMethod(item.ProductId);
                            }

                            //string cc = 

                            selledIdList.Add(selledList[0]["Column1"]);
                        }


                        

                    }
                    //Generate();

                    operationRef.dataStack= selledIdList;


                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "Session is expired.";
                    operationRef.errorShow = "Please re login to continue. Thank you.";
                }

            }
            catch (Exception ex)
            {

                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
                operationRef.exceptionDetail = ex.ToString();
            }
            return Json(operationRef);




            // Example: Insert into DB (Entity Framework or raw SQL)
          

            // _context.SaveChanges();

            //return Json(new { success = true, count = tableData.Count });
        }

        public class ItemDto
        {
            public int ProductId { get; set; }
            public string Price { get; set; } = "";
            public decimal Quantity { get; set; }
        }


        public class SelledDto
        {
            public int ProductId { get; set; }
           
        }



        [HttpPost]
        public IActionResult Generate()
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                string qrValues = "";

                QueryAccess queryAccess = new QueryAccess();

                OperationRef operationRefResult = queryAccess.LoadAllSoledTicketDataLastSelled();
                if (operationRefResult.isOperated)
                {
                    List<Dictionary<string, string>> operationRefResultList = (List<Dictionary<string, string>>)operationRefResult.dataStack;
                    qrValues = "Customer Name : " + operationRefResultList[0]["CREATED_BY_NAME"] + " Event ID : " + operationRefResultList[0]["EVENT_ID"];
                }


                var qrGenerator = new QRCodeGenerator();
                var qrCodeData = qrGenerator.CreateQrCode(qrValues, QRCodeGenerator.ECCLevel.Q);
                var qrCode = new PngByteQRCode(qrCodeData);
                var qrBytes = qrCode.GetGraphic(20);

                string qrBase64 = Convert.ToBase64String(qrBytes);

                // Send to View
                // ViewBag.QRCode = "data:image/png;base64," + qrBase64;
                //return View("QRCodeView");


                operationRef.dataStack = "data:image/png;base64," + qrBase64;
                // return Json(operationRef);

            }
            catch (Exception ex)
            {
                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
            }


            return Json(operationRef);


        }


        //[HttpPost]
        //public IActionResult Generate(List<string> dataListNew)
        //{
        //    OperationRef operationRef = new OperationRef();
        //    operationRef.isOperated = true;
        //    try
        //    {
        //        var qrGenerator = new QRCodeGenerator();
        //        var qrCodeData = qrGenerator.CreateQrCode("Hello World", QRCodeGenerator.ECCLevel.Q);
        //        var qrCode = new PngByteQRCode(qrCodeData);
        //        var qrBytes = qrCode.GetGraphic(20);

        //        string qrBase64 = Convert.ToBase64String(qrBytes);

        //        // Send to View
        //       // ViewBag.QRCode = "data:image/png;base64," + qrBase64;
        //        //return View("QRCodeView");


        //        operationRef.dataStack = "data:image/png;base64," + qrBase64;
        //       // return Json(operationRef);

        //    }
        //    catch (Exception ex)
        //    {
        //        operationRef.isOperated = false;
        //        operationRef.errorMessage = "Exception occured while on operation.";
        //        operationRef.errorShow = "Please contact System Administrator. Thank you.";
        //    }


        //    return Json(operationRef);


        //}





    }
}
