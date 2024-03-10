using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using CuraHMS.Data.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers
{
    public class ProductPositionController : Controller
    {

        private readonly CuraDbContext _context;

        public ProductPositionController(CuraDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.ProductList = _context.Tb_ProductBillData.OrderBy(x => x.ProductDataName).ToList();
            ViewBag.ProductListName = _context.Tb_ProductBillDataList.ToList();
            return View();

        }
       
        //public JsonResult UpdateEcoData(int EchoListId, string EchoListName, string EchoDataName)
        //{
        //    try
        //    {
        //        var rec = _context.Tb_EchoBillDataList.Find(EchoListId);
        //        rec.EchoListName = EchoDataName;
        //        _context.Tb_EchoBillDataList.Update(rec);

        //        var data = _context.Tb_EchoBillData.Find(rec.EchoDataId);
        //        data.EchoDataName = EchoListName;
        //        _context.Tb_EchoBillData.Update(data);

        //        _context.SaveChanges();
        //        return Json("Record Updated!!");
        //    }
        //    catch (Exception)
        //    {
        //        return Json("Some thing went wrong !!");
        //    }
        //}

        public JsonResult DeleteRecords(int id)
        {
            if (id != 0)
            {
                try
                {
                    var rec = _context.Tb_ProductBillDataList.Find(id);
                    _context.Tb_ProductBillDataList.Remove(rec);

                    var data = _context.Tb_ProductBillData.Find(rec.ProductDataId);
                    _context.Tb_ProductBillData.Remove(data);

                    _context.SaveChanges();

                   
                    return Json("Record deleted!!");
                }
                catch (Exception)
                {
                    return Json("Some thing went wrong !!");
                }
            }
            return Json("");
        }
        public JsonResult SaveProductList(int EchoDataId, string EchoDataName)
        {
            try
            {
                if (EchoDataId == 0)
                {
                    var obj = new Tb_ProductBillData();
                    obj.ProductDataName = EchoDataName;
                    _context.Tb_ProductBillData.Add(obj);
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
                else
                {
                    var obj = _context.Tb_ProductBillData.FirstOrDefault(x => x.ProductDataId == EchoDataId);
                    obj.ProductDataName = EchoDataName;
                    _context.SaveChanges();

                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult SaveProductListItem(Tb_ProductBillDataList tb_ProductBillDataList)
        {
            try
            {
                if (tb_ProductBillDataList.ProductListId == 0)
                {
                    _context.Tb_ProductBillDataList.Add(tb_ProductBillDataList);
                    _context.SaveChanges();
                    return Json("Created Successfully!");
                }
                else
                {
                    var obj = _context.Tb_ProductBillDataList.FirstOrDefault(x => x.ProductListId == tb_ProductBillDataList.ProductListId);
                    obj.ProductDataId = tb_ProductBillDataList.ProductDataId;
                    obj.ProductListName = tb_ProductBillDataList.ProductListName;
                    _context.SaveChanges();
                    return Json("Updated Successfully!");
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public JsonResult GetProductListName(int ProductListId)
        {
            try
            {
                var obj = _context.Tb_ProductBillDataList.FirstOrDefault(x => x.ProductListId == ProductListId); ;
                return Json(obj);
            }
            catch (Exception ex)
            {
                return Json("");
            }
        }

    }
}
