1. 创建视图U_A，包括使用三个以上地址进行下单购买过商品的用户的编号和昵称。



```sql
CREATE VIEW U_A
AS
SELECT User.Uno, User.Uname
FROM User, Order
WHERE User.uno = Order.uno
GROUP BY User.uno, User.Uname
HAVING COUNT(jDISTINCT Order.Ano) >=3;
```





















```sql
CREATE VIEW U_A
AS
SELECT User.Uno, User.Uname
FROM User, Order
WHERE User.Uno = Order.Uno
Group by User.Uno
Having Count(DISTINCT Ano>3)
```







2. 查询购买过商品名为“戴尔灵越3511”笔记本的用户ID、昵称和年龄（使用嵌套查询）。

```sql
SELECT User.Uno，User.Uname, User.age
From User, Order, Sub_Order, Item
Where User.Uno = Order.Uno
AND Order.no = Sub_order.no
AND sub_order.Ino = Item.Ino
AND Item.Iname = '戴尔灵越3511';
```



```sql
SELECT User.Uno，User.Uname, User.age
FROM User
Where User.Uno IN(
	SELECT Order.Uno
    From Order, Sub_order, Item
    WHERE Order.no = Sub_order.no
    AND Sub_order.Ino = Item.Ino
    AND Item.Iname = '戴尔灵越3511'
)
```









3. 查询在该平台购买过10单以上且每单包含至少三件商品的用户的ID。

```sql
SELECT Order.Uno
FROM Order
WHERE EXISTS(
	SELECT *
    FROM Sub_Order
    WHERE Sub_Order.no = Order.no
    HAVING COUNT(DISTINCT Sub_Order.Ino) >= 3;
)
GROUP BY uno
HAVING COUNT(no)>10;
```









4. 查询购买过华为品牌所有商品的用户的ID和昵称。

```sql
SELECT User.uno, User.Uname
FROM User
WHERE NOT EXISTS(
	SELECT *
    FROm Order, Sub_Order
    Where Order.Uno = User.Uno
    AND Sub_Order.no = Order.no
    AND NOT EXISTS(
    	SELECT *
        FROM Item
        WHERE Item.Ino = Sub_Order.Ino
        AND Item.brand = 'HUAWEI'
    )
)
```









5. 查询用户ID为“2101010101”的用户近30天的订单详情，包括每个订单的订单号、购买的商品名称、商品单价、购买数量、子订单总价、订单总价。

```sql
SELECT Order.no, Item.Iname. Item.price, Sub_order.number, Sub_order.sum_price, Order.total_price
FROM Order,Item,Sub_Order
WHERE Order.Uno = 2101010101
AND getdate().dd - Order.order_time.dd <=30
AND Order.no = Sub_Order.no
AND Sub_Order.Ino = Item.Ino
```









6. 查询下单总价大于该用户所有订单平均总价金额的、且收件地址为非默认地址的订单情况，包括用户ID、订单编号、订单总价。

```sql
SELECT x.uno, x.no, x.total_price
FROM Order x
WHERE EXITST(
	SELECT *
    FROM Order y
    WHERE y.uno = x.uno
    AND x.total_price > AVG(y.total_price)
)
```









7. 给订单增加一个新列Ostate，含义为订单状态，类型为varchar(8)，取值限定为{“已接单”，“等待发货”，“已发货”，“完成”}。

```sql
ALTER TABLE Order
ADD COLUMN Ostate varchar(8) check values IN(“已接单”，“等待发货”，“已发货”，“完成”);
```











8. 如果该订单涉及的所有商品的库存量都不少于该订单的销售量，则将该订单的状态更新为“等待发货”。

```sql
UPDATE Order
SET Ostate = 'wait'
WHERE EXISTS(
	SELECT *
	FROM Sub_order,Item
	WHERE Sub_order.no = Order.no
	AND Item.Ino = Sub_Order.Ino
	AND Sub_order.number <= Item.amount
)
```











9. 删除所有注册时间超过两年（含两年）未下过订单的所有用户

```sql
DELETE FROM User
WHERE DATEDIFF(getdate(),User.reg_time).yy >= 2
```













10. 将商品表上的查询权限和对库存量的更新权限授权给用户U5，并允许U5可以传播这些权限。

```sql
GRANT SELECT,UPDATE(amount)
ON Item
TO U5
WITH GRANT OPTIon;
```

