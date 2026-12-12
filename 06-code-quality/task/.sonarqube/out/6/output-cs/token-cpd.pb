è<
xC:\Users\VadymKorzh\Documents\source\mentoring\06-code-quality\task\CartService\CartService.BLL\ProductUpdateListener.cs
	namespace 	
CartService
 
. 
BLL 
; 
public

 
class

 !
ProductUpdateListener

 "
(

" #
ILogger 
< !
ProductUpdateListener !
>! "
logger# )
,) *
IMessageBusClient 
messageBusClient &
,& '
IServiceProvider 
serviceProvider $
)$ %
:& '
BackgroundService( 9
{ 
private 
const 
int 
MaxRetryCount #
=$ %
$num& '
;' (
private 
static 
readonly 
TimeSpan $
BaseRetryDelay% 3
=4 5
TimeSpan6 >
.> ?
FromSeconds? J
(J K
$numK L
)L M
;M N
private 
readonly 
ILogger 
< !
ProductUpdateListener 2
>2 3
_logger4 ;
=< =
logger> D
;D E
private 
readonly 
IMessageBusReceiver (
	_receiver) 2
=3 4
messageBusClient5 E
.E F
CreateReceiverF T
(T U
)U V
;V W
private 
readonly 
IServiceProvider %
_serviceProvider& 6
=7 8
serviceProvider9 H
;H I
	protected 
override 
async 
Task !
ExecuteAsync" .
(. /
CancellationToken/ @
stoppingTokenA N
)N O
{ 
_logger 
. 
LogInformation 
( 
$str A
)A B
;B C
try 
{ 	
await 
foreach 
( 
Message "
<" #
ProductUpdate# 0
>0 1
message2 9
in: <
	_receiver= F
.F G&
ReceiveProductUpdatesAsyncG a
(a b
stoppingTokenb o
)o p
. 
WithCancellation !
(! "
stoppingToken" /
)/ 0
)0 1
{ 
try 
{   
using!! 
IServiceScope!! '
scope!!( -
=!!. /
_serviceProvider!!0 @
.!!@ A
CreateScope!!A L
(!!L M
)!!M N
;!!N O
var"" 
cartManager"" #
=""$ %
scope""& +
.""+ ,
ServiceProvider"", ;
.""; <
GetRequiredService""< N
<""N O
CartManager""O Z
>""Z [
(""[ \
)""\ ]
;""] ^
IList$$ 
<$$ 
Cart$$ 
>$$ 
carts$$  %
=$$& '
await$$( -
cartManager$$. 9
.$$9 :
GetAllCartsAsync$$: J
($$J K
)$$K L
;$$L M
foreach%% 
(%% 
Cart%% !
cart%%" &
in%%' )
carts%%* /
)%%/ 0
{&& 
await'' 

UpdateCart'' (
(''( )
cartManager'') 4
,''4 5
cart''6 :
,'': ;
message''< C
.''C D
Payload''D K
)''K L
;''L M
}(( 
await** 
	_receiver** #
.**# $ 
CompleteMessageAsync**$ 8
(**8 9
message**9 @
)**@ A
;**A B
}++ 
catch,, 
(,, 
	Exception,,  
ex,,! #
),,# $
{-- 
if.. 
(.. 
message.. 
...  

RetryCount..  *
>=..+ -
MaxRetryCount... ;
)..; <
{// 
_logger00 
.00  
LogError00  (
(00( )
ex00) +
,00+ ,
$str11 
,	11 €
message22 #
.22# $
	MessageId22$ -
,22- .
message22/ 6
.226 7

RetryCount227 A
)22A B
;22B C
await33 
	_receiver33 '
.33' ("
DeadLetterMessageAsync33( >
(33> ?
message33? F
,33F G
ex33H J
.33J K
Message33K R
,33R S
stoppingToken33T a
)33a b
;33b c
}44 
else55 
{66 
TimeSpan77  
delay77! &
=77' (
BaseRetryDelay77) 7
*778 9
Math77: >
.77> ?
Pow77? B
(77B C
$num77C D
,77D E
message77F M
.77M N

RetryCount77N X
)77X Y
;77Y Z
_logger88 
.88  
LogError88  (
(88( )
ex88) +
,88+ ,
$str	99 
,
99 ‘
message:: #
.::# $
	MessageId::$ -
,::- .
delay::/ 4
,::4 5
message::6 =
.::= >

RetryCount::> H
+::I J
$num::K L
,::L M
MaxRetryCount::N [
)::[ \
;::\ ]
await;; 
	_receiver;; '
.;;' (
ScheduleRetryAsync;;( :
(;;: ;
message;;; B
,;;B C
delay;;D I
,;;I J
stoppingToken;;K X
);;X Y
;;;Y Z
}<< 
}== 
}>> 
}?? 	
catch@@ 
(@@ &
OperationCanceledException@@ )
)@@) *
{AA 	
_loggerBB 
.BB 
LogInformationBB "
(BB" #
$strBB# E
)BBE F
;BBF G
}CC 	
}DD 
privateFF 
staticFF 
asyncFF 
TaskFF 

UpdateCartFF (
(FF( )
CartManagerFF) 4
managerFF5 <
,FF< =
CartFF> B
cartFFC G
,FFG H
ProductUpdateFFI V
productUpdateFFW d
)FFd e
{GG 
intHH 
	productIdHH 
=HH 
productUpdateHH %
.HH% &
	ProductIdHH& /
;HH/ 0
foreachII 
(II 
CartItemII 
itemII 
inII !
cartII" &
.II& '
GetItemsII' /
(II/ 0
)II0 1
)II1 2
{JJ 	
ifKK 
(KK 
itemKK 
.KK 
IdKK 
==KK 
	productIdKK $
)KK$ %
{LL 
CartItemMM 
updatedItemMM $
=MM% &
newMM' *
(MM* +
)MM+ ,
{NN 
IdOO 
=OO 
itemOO 
.OO 
IdOO  
,OO  !
ImagePP 
=PP 
itemPP  
.PP  !
ImagePP! &
,PP& '
NameQQ 
=QQ 
productUpdateQQ (
.QQ( )
NameQQ) -
??QQ. 0
itemQQ1 5
.QQ5 6
NameQQ6 :
,QQ: ;
PriceRR 
=RR 
productUpdateRR )
.RR) *
PriceRR* /
??RR0 2
itemRR3 7
.RR7 8
PriceRR8 =
,RR= >
QuantitySS 
=SS 
productUpdateSS ,
.SS, -
AmountSS- 3
??SS4 6
itemSS7 ;
.SS; <
QuantitySS< D
}TT 
;TT 
awaitUU 
managerUU 
.UU 
UpdateCartItemAsyncUU 1
(UU1 2
cartUU2 6
.UU6 7
KeyUU7 :
,UU: ;
updatedItemUU< G
)UUG H
;UUH I
}VV 
}WW 	
}XX 
}YY ’#
nC:\Users\VadymKorzh\Documents\source\mentoring\06-code-quality\task\CartService\CartService.BLL\CartManager.cs
	namespace 	
CartService
 
. 
BLL 
; 
public 
class 
CartManager 
( 
ICartRepository (
cartRepository) 7
)7 8
{ 
private 
readonly 
ICartRepository $
_cartRepository% 4
=5 6
cartRepository7 E
;E F
public

 

Task

 
<

 
IList

 
<

 
Cart

 
>

 
>

 
GetAllCartsAsync

 -
(

- .
)

. /
=>

0 2
_cartRepository

3 B
.

B C
GetAllCartsAsync

C S
(

S T
)

T U
;

U V
public 

async 
Task 
< 
IList 
< 
CartItem $
>$ %
?% &
>& '
GetCartItemsAsync( 9
(9 :
string: @
cartKeyA H
)H I
{ 
Cart 
? 
cart 
= 
await 
_cartRepository *
.* +
GetCartAsync+ 7
(7 8
cartKey8 ?
)? @
;@ A
return 
cart 
? 
. 
GetItems 
( 
) 
;  
} 
public 

async 
Task 
AddItemToCartAsync (
(( )
string) /
cartKey0 7
,7 8
CartItem9 A
itemB F
)F G
{ 
Cart 
cart 
= 
await 
_cartRepository )
.) *
GetCartAsync* 6
(6 7
cartKey7 >
)> ?
??@ B
newC F
CartG K
(K L
cartKeyL S
)S T
;T U
cart 
. 
AddItem 
( 
item 
) 
; 
await 
_cartRepository 
. 
SaveCartAsync +
(+ ,
cart, 0
)0 1
;1 2
} 
public 

async 
Task 
UpdateCartItemAsync )
() *
string* 0
cartKey1 8
,8 9
CartItem: B
itemC G
)G H
{ 
Cart 
? 
cart 
= 
await 
_cartRepository *
.* +
GetCartAsync+ 7
(7 8
cartKey8 ?
)? @
;@ A
if 

( 
cart 
is 
null 
) 
{ 	
throw 
new  
KeyNotFoundException *
(* +
$"+ -
$str- <
{< =
cartKey= D
}D E
$strE U
"U V
)V W
;W X
}   	
cart"" 
."" 

UpdateItem"" 
("" 
item"" 
)"" 
;"" 
await## 
_cartRepository## 
.## 
SaveCartAsync## +
(##+ ,
cart##, 0
)##0 1
;##1 2
}$$ 
public&& 

async&& 
Task&& 
<&& 
bool&& 
>&& #
RemoveItemFromCartAsync&& 3
(&&3 4
string&&4 :
cartKey&&; B
,&&B C
int&&D G
itemId&&H N
)&&N O
{'' 
Cart(( 
?(( 
cart(( 
=(( 
await(( 
_cartRepository(( *
.((* +
GetCartAsync((+ 7
(((7 8
cartKey((8 ?
)((? @
;((@ A
if)) 

()) 
cart)) 
is)) 
not)) 
null)) 
&&)) 
cart))  $
.))$ %

RemoveItem))% /
())/ 0
itemId))0 6
)))6 7
)))7 8
{** 	
await++ 
_cartRepository++ !
.++! "
SaveCartAsync++" /
(++/ 0
cart++0 4
)++4 5
;++5 6
return,, 
true,, 
;,, 
}-- 	
return// 
false// 
;// 
}00 
}11 