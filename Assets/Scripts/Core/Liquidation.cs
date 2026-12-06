using System;
namespace LiquidationTycoon.Core {
 public sealed class Liquidation {
 public long Cash {get; private set;}
 public int Stock {get; private set;}
 public int Day {get; private set;}
 public bool Closed {get; private set;}
 public int Discount {get; private set;}
 public Liquidation(long cash, long acquisition, int stock) {
 if(cash<0 || acquisition<0 || acquisition>cash || stock<0) throw new ArgumentOutOfRangeException();
 Cash=cash-acquisition; Stock=stock;
 }
 public void SetDiscount(int percent) { if(Closed || percent<0 || percent>95) throw new InvalidOperationException(); Discount=percent; }
 public int TradeDay(int demand, long listPrice, long operatingCost) {
 if(Closed || Day>=7 || demand<0 || listPrice<0 || operatingCost<0) throw new InvalidOperationException();
 int sold=Math.Min(Stock,demand);
 long next=checked(Cash+checked(sold*checked(listPrice*(100-Discount)/100))-operatingCost);
 Cash=next; Stock-=sold; Day++; return sold;
 }
 public void Close(long salvagePerUnit) {
 if(Closed || salvagePerUnit<0) throw new InvalidOperationException();
 Cash=checked(Cash+checked(Stock*salvagePerUnit)); Stock=0; Closed=true;
 }
 }
}
