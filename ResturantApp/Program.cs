// See https://aka.ms/new-console-template for more information
using ResturantApp.Classes;
Console.WriteLine("مرحبا!");
 
ClsClient oClient = new ClsClient(1,2,"444",3334,
    "krm", "krm@gmal.com","23232");
oClient.DisplayInfo();

ClsUser user = new ClsResturant();
user.DisplayInfo();
user = new ClsAdmin();
user.DisplayInfo();

Interface1 <ClsClient> oRepo = new ClsClient(1,2,"3344",322323,
    "qdedq","dcc@ccec.com", "422324");