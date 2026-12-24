1. 创建视图U_A，包括使用三个以上地址进行下单购买过商品的用户的编号和昵称。

```sql
CREATE VIEW U_A
AS
SELECT User.Uno, User.Uname
FROM User
Where User.Uno IN (
	SELECT Order.Uno
    FROM Order
    Group BY(Order.uno)
    having COUNT(DISTINCT Order.Ano)>=3
)
```



2. 查询购买过商品名为“戴尔灵越3511”笔记本的用户ID、昵称和年龄

```sql
SELECT User.Uno,Uname,age
from User, Order, Sub_order, Item
WHERE User.Uno = Order.Uno 
AND Order.no = Sub_order.no
AND Sub_order.Ino = Item.Ino
AND Item.Iname = '戴尔灵越3511'
```



3. 查询在该平台购买过10单以上且每单包含至少三件商品的用户的ID。

```sql
SELECT Uno
FROM Order,Sub_order
WHERE Order.no = Sub_order.no
AND Sub_order.number >= 3
GROUP BY(Order.Uno)
HAVING COUNT(Order.no)>10;
```



```sql
SELECT Uno
FROM Order
WHERE EXISTS(
	SELECT *
	FROM Sub_order
	WHERE Sub_order.no = Order.no
	HAVING COUNT(DISTINCT SUb_order.Ino)>=3
)
GROUP BY(DISTINCT -+Order.uno)
HAVING COUNT(Order.no)>10;
```



4. 查询购买过华为品牌所有商品的用户的ID和昵称。

```sql
SELECT Uno,Uname
FROM User
WHERE NOT EXISTS(
	SELECT * 
	FROM Item
	WHERE Item.brand='华为'
	AND NOT EXISTS(
		SELECT *
		FROM Order, Sub_order
		WHERE Sub_order.no = Order.no
		And Sub_order.Ino = Item.Ino
		AND Order.Uno = User.Uno
	)
)
```



5. 查询用户ID为“2101010101”的用户近30天的订单详情，包括每个订单的订单号、购买的商品名称、商品单价、购买数量、子订单总价、订单总价。

```sql
SELECT no, x.Iname, x.price, z.number, y.total_price
FROM Item x, Order y, Sub_order z
WHERE y.Uno = '2101010101'
AND Sub_order.no = Order.no
AND gettime('dd')-y.order_time.dd <= 30
```



6. 查询下单总价大于该用户所有订单平均总价金额的、且收件地址为非默认地址的订单情况，包括用户ID、订单编号、订单总价。

```sql
SELECT x.Uno, x.no, x.total_price
FROM Order x, UA
WHERE total_price > (
	SELECT AVG(y.toal_price)
	FROM Order y
	Where y.uno = x.uno
)
AND x.Ano = UA.Ano
AND UA.isDefault = false;
```



7. 给订单增加一个新列Ostate，含义为订单状态，类型为varchar(8)，取值限定为{“已接单”，“等待发货”，“已发货”，“完成”}。

```sql
ALTER TABLE Order
ADD COLUMN Ostate varchar(8) CHECK Ostate IN (“已接单”，“等待发货”，“已发货”，“完成”);
```



8. 如果该订单涉及的所有商品的库存量都不少于该订单的销售量，则将该订单的状态更新为“等待发货”。

遇到这种 都 的，要注意了，我们一般用的是存在，所以要转化为NOT EXISTS表达全部语义

```sql
UPDATE Order
SET OState = “等待发货”
WHERE NOT EXISTS(
	SELECT *
	FROM Sub_Order，Item
	WHERE Order.no = Sub_order.no
	AND Sub_order.Ino = Item.Ino
    AND Sub_order.number > Item.amount
);
```



9. 删除所有注册时间超过两年（含两年）未下过订单的所有用户。

```sql
DELETE FROM User
WHERE EXISTS(
	SELECT *
	FROM Order
	WHERE Order.uno = User.uno
	AND 2025-Order.order_time.yyyy >=2
)
```



10. 将商品表上的查询权限和对库存量的更新权限授权给用户U5，并允许U5可以传播这些权限。

```sql
GRANT SELECT, UPDATE(amount) ON Item
TO U5
WITH　GRANT　OPTION;
```

