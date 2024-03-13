

IF EXISTS ( SELECT  *
            FROM    sys.objects
            WHERE   object_id = OBJECT_ID(N'VW_PrintPharmacyBillDetails')
                    AND type IN ( N'V') ) 
DROP View VW_PrintPharmacyBillDetails

Go
CREATE View VW_PrintPharmacyBillDetails
AS

SELECT ps.PharmacySaleId as PharmacySaleId,psi.PharmacySaleItemId as Id,sd.StockId,pr.ProductInformationId,pr.ProductName,HNSCode,DiscountAmount,
psi.Quantity,psi.SalePrice,psi.Amount,sd.ExpiryDate,CAST('0' as bit) bReturn,ps.BillNo,'' as ReturnItemNo, ps.CreatedDate FROM Tb_PharmacySaleItemDetails psi
JOIN Tb_PharmacySaleDetails ps on psi.PharmacySaleId =ps.PharmacySaleId
LEFT JOIN Tb_ProductInformation pr on psi.ProductInformationId =pr.ProductInformationId
LEFT JOIN Tb_StockDetails sd on pr.ProductInformationId =sd.ProductInformationId and psi.Batch=sd.BatchDes

UNION
SELECT ps.PharmacySaleReturnId as PharmacySaleId,psi.PharmacySaleItemReturnId as Id,sd.StockId,pr.ProductInformationId,pr.ProductName,HNSCode,DiscountAmount,
psi.Quantity,psi.SalePrice,psi.Amount,sd.ExpiryDate,CAST('1' as bit) bReturn,ps.BillNo,ReturnItemNo, ps.CreatedDate FROM Tb_PharmacySaleItemReturnDetails psi
JOIN Tb_PharmacySaleReturnDetails ps on psi.PharmacySaleReturnId =ps.PharmacySaleReturnId
LEFT JOIN Tb_ProductInformation pr on psi.ProductInformationId =pr.ProductInformationId
LEFT JOIN Tb_StockDetails sd on pr.ProductInformationId =sd.ProductInformationId and psi.Batch=sd.BatchDes
