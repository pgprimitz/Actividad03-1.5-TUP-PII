/* 1.61 */
using ProyectoFacturacion_392025_PII.Data;
using ProyectoFacturacion_392025_PII.Domain;
using ProyectoFacturacion_392025_PII.Services;

// -------------------------------------------------- //
    OldArticleServices oServices = new OldArticleServices();
// -------------------------------------------------- //
    OldBudgetServices oBudgets = new OldBudgetServices();

Console.WriteLine("EJERCICIO 1.5 ACT 1 PARTE 1");

//// 01 ////////////////////////////////////////////////

List<OldArticle> list = oServices.GetAll();
if (list.Count > 0)
{
    Console.WriteLine("\nLista de articulos: ");
    foreach (OldArticle a in list)
    {
        Console.WriteLine(a);
    }
}
else
{
    Console.WriteLine("No hay articulos");
}

//// 02 ////////////////////////////////////////////////

//Article aID = oServices.GetArticle(1); // 1.62 Traemos el articulo por ID

//Console.WriteLine("\nObtener el articulo por ID: ");
//if (aID != null) // 1.63 Validamos si existe si existe concatenamos sino mensaje de auto destruccion
//{
//    Console.WriteLine(aID);
//}
//else
//{
//    Console.WriteLine("No se encontro el articulo con ese ID");
//}

//// 03 //////////////////////////////////////////////////

//bool aDelete = oServices.DeleteArticle(11); // 1.66 Borramos el articulo por ID

//Console.WriteLine("\nBorrar el articulo por ID: ");
//if (aDelete == true)
//{ Console.WriteLine("Articulo borrado correctamente"); }
//else
//{ Console.WriteLine("No se pudo borrar el articulo"); }

///// 04 /////////////////////////////////////////////////

//Article newArticle = new Article(); // 1.64 Creamos un nuevo articulo
//{
//    newArticle.idArticle = 17; // Si agregamos un 0 crea un articulo si es un numero | Si el ID ya existe hace un insert
//    newArticle.Name = "Latita de Coca";
//    newArticle.Price = 100;
//    newArticle.Active = true;
//}

//bool aSave = oServices.SaveArticle(newArticle); // 1.65 Guardamos el articulo

//Console.WriteLine("\nGuardar el articulo: ");
//if (aSave)
//{ Console.WriteLine("Articulo guardado correctamente"); }
//else
//{ Console.WriteLine("No se pudo guardar el articulo"); }

//// 05 //////////////////////////////////////////////////

//List<Budget> todas = oBudgets.GetAllBudgets();
//Console.WriteLine("\nLista de facturas: ");
//if (todas.Count == 0)
//{
//    Console.WriteLine("No hay facturas para mostrar");
//}
//else
//{
//    foreach (Budget budget in todas)
//    {
//        Console.WriteLine(budget.ToString());
//    }
//}

//// 06 //////////////////////////////////////////////////

//Budget aBg = oBudgets.GetBudgetById(2); // Traemos el articulo por ID

//Console.WriteLine("\nFactura filtrada por ID: ");
//if (aBg != null) // 1.63 Validamos si existe si existe concatenamos sino mensaje de auto destruccion
//{
//    Console.WriteLine(aBg);
//}
//else
//{
//    Console.WriteLine("No se encontro el articulo con ese ID");
//}

//// 07 //////////////////////////////////////////////////

//bool adelete = oBudgets.DeleteBudget(100); // 1.66 borramos el articulo por id

//Console.WriteLine("\nBorrar la factura por ID: ");
//if (adelete == true)
//{ Console.WriteLine("Factura borrada correctamente"); }
//else
//{ Console.WriteLine("No se pudo borrar la factura"); }

//// 08 //////////////////////////////////////////////////

//Budget newBudget = new Budget();
//{
//    newBudget.Client = "101 Lord Pablo Pro";
//    PayMethod newPayMethod = new PayMethod() { Id = 2, Name = "Cash" };
//    newBudget.PayMethod = newPayMethod;
//    newBudget.Active = true;
//}

//Crear Detalle
//BudgetDetails newDetails = new BudgetDetails();
//{
//    newDetails.Article = new Article();
//    newDetails.Article.idArticle = 1; // Traemos el articulo por ID
//    newDetails.Quantity = 5;
//    newDetails.Budget = newBudget;
//}
//Agregar los detalles al presupuesto
//newBudget.AddDetail(newDetails);

//bool bSave = oBudgets.AddBudget(newBudget);

//Console.WriteLine("\nGuardar una nueva factura: ");
//if (bSave)
//{ Console.WriteLine("Factura guardado correctamente"); }
//else
//{ Console.WriteLine("No se pudo guardar la factura"); }


// 09 //////////////////////////////////////////////////