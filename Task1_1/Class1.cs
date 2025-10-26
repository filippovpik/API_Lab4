using System;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace Task1_1
{
    [Transaction(TransactionMode.Manual)]
    public class WallTool : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            //Get all walls
            var walls = new FilteredElementCollector(doc)
                .OfClass(typeof(Wall))
                .OfType<Wall>()
                .ToList();

            if (walls.Count > 0)
            {
                using (Transaction t = new Transaction(doc, "Заполнение комментария"))
                {
                    t.Start();

                    int count = 0;
                    double max = 0.0;
                    double min = 0.0;
                    double average = 0.0;

                    //Sort the list of walls by length
                    var sortedByLength = walls
                            .OrderBy(wall => wall.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH).AsDouble());

                    //Find number of walls
                    count = walls.Count();

                    //Find Min
                    min = walls.Min(wall => wall.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH).AsDouble());

                    //Find Max
                    max = walls.Max(wall => wall.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH).AsDouble());

                    //Avarage lenght
                    average = Math.Round(walls.Average(wall => wall.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH).AsDouble()), 2);

                    //Add a commentary min
                    Parameter commentMinParam = sortedByLength.First().LookupParameter("Комментарии");
                    commentMinParam.Set("Самая короткая стена");

                    //Add a commentary max
                    Parameter commentMaxParam = sortedByLength.Last().LookupParameter("Комментарии");
                    commentMaxParam.Set("Самая длинная стена");

                    t.Commit();

                    TaskDialog.Show("Done", $"Total wall count {count}\r\n Max length of walls {max}\r\n Min length of walls {min}\r\n Average length of walls {average}");
                }
            }
            else
            {
                TaskDialog.Show("Done", "Нет стен в проекте");

            }
            return Result.Succeeded;
        }
    }
}
