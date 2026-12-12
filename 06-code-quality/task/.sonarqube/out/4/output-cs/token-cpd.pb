ﬁ
ÇC:\Users\VadymKorzh\Documents\source\mentoring\06-code-quality\task\MessageBus\MessageBus.AzureServiceBus\AzureServiceBusSender.cs
	namespace 	

MessageBus
 
. 
AzureServiceBus $
;$ %
internal 
class	 !
AzureServiceBusSender $
($ %
ServiceBusSender% 5
sender6 <
,< =
ILogger> E
<E F!
AzureServiceBusSenderF [
>[ \
logger] c
)c d
:e f
IMessageBusSenderg x
,x y
IAsyncDisposable	z ä
{		 
private

 
readonly

 
ServiceBusSender

 %
_sender

& -
=

. /
sender

0 6
;

6 7
private 
readonly 
ILogger 
< !
AzureServiceBusSender 2
>2 3
_logger4 ;
=< =
logger> D
;D E
public 

async 
Task "
SendProductUpdateAsync ,
(, -
ProductUpdate- :
update; A
)A B
{ 
var 
message 
= 
new 
ServiceBusMessage +
(+ ,
new, /

BinaryData0 :
(: ;
update; A
)A B
)B C
;C D
try 
{ 	
await 
_sender 
. 
SendMessageAsync *
(* +
message+ 2
)2 3
;3 4
} 	
catch 
( 
ServiceBusException "
ex# %
)% &
{ 	
_logger 
. 
LogError 
( 
ex 
,  
$str! a
,a b
updatec i
.i j
	ProductIdj s
)s t
;t u
throw 
; 
} 	
} 
public 

async 
	ValueTask 
DisposeAsync '
(' (
)( )
{ 
await 
_sender 
. 
DisposeAsync "
(" #
)# $
;$ %
} 
} √L
ÑC:\Users\VadymKorzh\Documents\source\mentoring\06-code-quality\task\MessageBus\MessageBus.AzureServiceBus\AzureServiceBusReceiver.cs
	namespace 	

MessageBus
 
. 
AzureServiceBus $
;$ %
internal		 
class			 #
AzureServiceBusReceiver		 &
(		& '
ServiceBusReceiver		' 9
receiver		: B
,		B C
ServiceBusSender		D T
retrySender		U `
)		` a
:

 
IMessageBusReceiver

 
,

 
IAsyncDisposable

 +
{ 
private 
const 
string 
RetryCountProperty +
=, -
$str. :
;: ;
private 
readonly 
ServiceBusReceiver '
	_receiver( 1
=2 3
receiver4 <
;< =
private 
readonly 
ServiceBusSender %
_retrySender& 2
=3 4
retrySender5 @
;@ A
private 
readonly  
ConcurrentDictionary )
<) *
string* 0
,0 1%
ServiceBusReceivedMessage2 K
>K L
	_messagesM V
=W X
newY \
(\ ]
)] ^
;^ _
public 

async 
IAsyncEnumerable !
<! "
Message" )
<) *
ProductUpdate* 7
>7 8
>8 9&
ReceiveProductUpdatesAsync: T
(T U
[U V"
EnumeratorCancellationV l
]l m
CancellationTokenn 
token
Ä Ö
)
Ö Ü
{ 
await 
foreach 
( %
ServiceBusReceivedMessage 0
	sbMessage1 :
in; =
	_receiver> G
.G H 
ReceiveMessagesAsyncH \
(\ ]
token] b
)b c
)c d
{ 	
	_messages 
[ 
	sbMessage 
.  
	MessageId  )
]) *
=+ ,
	sbMessage- 6
;6 7
ProductUpdate 
? 
productUpdate (
=) *
	sbMessage+ 4
.4 5
Body5 9
.9 :
ToObjectFromJson: J
<J K
ProductUpdateK X
>X Y
(Y Z
)Z [
;[ \
if 
( 
productUpdate 
!=  
null! %
)% &
{ 
int 

retryCount 
=  
	sbMessage! *
.* +!
ApplicationProperties+ @
.@ A
TryGetValueA L
(L M
RetryCountPropertyM _
,_ `
outa d
objecte k
?k l
valuem r
)r s
&&t v
valuew |
is} 
int
Ä É
count
Ñ â
? 
count 
: 
$num 
; 
Message 
< 
ProductUpdate %
>% &
message' .
=/ 0
new1 4
(4 5
)5 6
{   
	MessageId!! 
=!! 
	sbMessage!!  )
.!!) *
	MessageId!!* 3
,!!3 4
Payload"" 
="" 
productUpdate"" +
,""+ ,

RetryCount## 
=##  

retryCount##! +
}$$ 
;$$ 
yield%% 
return%% 
message%% $
;%%$ %
}&& 
}'' 	
}(( 
public** 

async** 
Task**  
CompleteMessageAsync** *
(*** +
Message**+ 2
message**3 :
)**: ;
{++ 
if,, 

(,, 
	_messages,, 
.,, 
TryGetValue,, !
(,,! "
message,," )
.,,) *
	MessageId,,* 3
,,,3 4
out,,5 8%
ServiceBusReceivedMessage,,9 R
?,,R S
	sbMessage,,T ]
),,] ^
),,^ _
{-- 	
await.. 
	_receiver.. 
...  
CompleteMessageAsync.. 0
(..0 1
	sbMessage..1 :
)..: ;
;..; <
	_messages// 
.// 
	TryRemove// 
(//  
message//  '
.//' (
	MessageId//( 1
,//1 2
out//3 6
_//7 8
)//8 9
;//9 :
}00 	
}11 
public33 

async33 
Task33 
AbandonMessageAsync33 )
(33) *
Message33* 1
message332 9
)339 :
{44 
if55 

(55 
	_messages55 
.55 
TryGetValue55 !
(55! "
message55" )
.55) *
	MessageId55* 3
,553 4
out555 8%
ServiceBusReceivedMessage559 R
?55R S
	sbMessage55T ]
)55] ^
)55^ _
{66 	
await77 
	_receiver77 
.77 
AbandonMessageAsync77 /
(77/ 0
	sbMessage770 9
)779 :
;77: ;
	_messages88 
.88 
	TryRemove88 
(88  
message88  '
.88' (
	MessageId88( 1
,881 2
out883 6
_887 8
)888 9
;889 :
}99 	
}:: 
public<< 

async<< 
Task<< 
ScheduleRetryAsync<< (
(<<( )
Message<<) 0
message<<1 8
,<<8 9
TimeSpan<<: B
delay<<C H
,<<H I
CancellationToken<<J [
token<<\ a
=<<b c
default<<d k
)<<k l
{== 
if>> 

(>> 
!>> 
	_messages>> 
.>> 
TryGetValue>> "
(>>" #
message>># *
.>>* +
	MessageId>>+ 4
,>>4 5
out>>6 9%
ServiceBusReceivedMessage>>: S
?>>S T
	sbMessage>>U ^
)>>^ _
)>>_ `
{?? 	
return@@ 
;@@ 
}AA 	
ServiceBusMessageCC 
retryMessageCC &
=CC' (
newCC) ,
(CC, -
	sbMessageCC- 6
.CC6 7
BodyCC7 ;
)CC; <
{DD 	
ContentTypeEE 
=EE 
	sbMessageEE #
.EE# $
ContentTypeEE$ /
,EE/ 0
SubjectFF 
=FF 
	sbMessageFF 
.FF  
SubjectFF  '
}GG 	
;GG	 

foreachII 
(II 
KeyValuePairII 
<II 
stringII $
,II$ %
objectII& ,
>II, -
propertyII. 6
inII7 9
	sbMessageII: C
.IIC D!
ApplicationPropertiesIID Y
)IIY Z
{JJ 	
retryMessageKK 
.KK !
ApplicationPropertiesKK .
[KK. /
propertyKK/ 7
.KK7 8
KeyKK8 ;
]KK; <
=KK= >
propertyKK? G
.KKG H
ValueKKH M
;KKM N
}LL 	
retryMessageNN 
.NN !
ApplicationPropertiesNN *
[NN* +
RetryCountPropertyNN+ =
]NN= >
=NN? @
messageNNA H
.NNH I

RetryCountNNI S
+NNT U
$numNNV W
;NNW X
awaitPP 
_retrySenderPP 
.PP  
ScheduleMessageAsyncPP /
(PP/ 0
retryMessagePP0 <
,PP< =
DateTimeOffsetPP> L
.PPL M
UtcNowPPM S
.PPS T
AddPPT W
(PPW X
delayPPX ]
)PP] ^
,PP^ _
tokenPP` e
)PPe f
;PPf g
awaitQQ 
	_receiverQQ 
.QQ  
CompleteMessageAsyncQQ ,
(QQ, -
	sbMessageQQ- 6
,QQ6 7
tokenQQ8 =
)QQ= >
;QQ> ?
	_messagesRR 
.RR 
	TryRemoveRR 
(RR 
messageRR #
.RR# $
	MessageIdRR$ -
,RR- .
outRR/ 2
_RR3 4
)RR4 5
;RR5 6
}SS 
publicUU 

asyncUU 
TaskUU "
DeadLetterMessageAsyncUU ,
(UU, -
MessageUU- 4
messageUU5 <
,UU< =
stringUU> D
reasonUUE K
,UUK L
CancellationTokenUUM ^
tokenUU_ d
=UUe f
defaultUUg n
)UUn o
{VV 
ifWW 

(WW 
	_messagesWW 
.WW 
TryGetValueWW !
(WW! "
messageWW" )
.WW) *
	MessageIdWW* 3
,WW3 4
outWW5 8%
ServiceBusReceivedMessageWW9 R
?WWR S
	sbMessageWWT ]
)WW] ^
)WW^ _
{XX 	
awaitYY 
	_receiverYY 
.YY "
DeadLetterMessageAsyncYY 2
(YY2 3
	sbMessageYY3 <
,YY< =
deadLetterReasonYY> N
:YYN O
reasonYYP V
,YYV W
cancellationTokenYYX i
:YYi j
tokenYYk p
)YYp q
;YYq r
	_messagesZZ 
.ZZ 
	TryRemoveZZ 
(ZZ  
messageZZ  '
.ZZ' (
	MessageIdZZ( 1
,ZZ1 2
outZZ3 6
_ZZ7 8
)ZZ8 9
;ZZ9 :
}[[ 	
}\\ 
public^^ 

async^^ 
	ValueTask^^ 
DisposeAsync^^ '
(^^' (
)^^( )
{__ 
await`` 
	_receiver`` 
.`` 
DisposeAsync`` $
(``$ %
)``% &
;``& '
awaitaa 
_retrySenderaa 
.aa 
DisposeAsyncaa '
(aa' (
)aa( )
;aa) *
}bb 
}cc Ã
èC:\Users\VadymKorzh\Documents\source\mentoring\06-code-quality\task\MessageBus\MessageBus.AzureServiceBus\AzureServiceBusClientConfiguration.cs
	namespace 	

MessageBus
 
. 
AzureServiceBus $
;$ %
public 
class .
"AzureServiceBusClientConfiguration /
{ 
public 

string 
? #
FullyQualifiedNamespace *
{+ ,
get- 0
;0 1
init2 6
;6 7
}8 9
public 

required 
string 
ProductUpdateQueue -
{. /
get0 3
;3 4
init5 9
;9 :
}; <
public		 

TokenCredential		 
?		 

Credential		 &
{		' (
get		) ,
;		, -
init		. 2
;		2 3
}		4 5
public

 

string

 
?

 
ConnectionString

 #
{

$ %
get

& )
;

) *
init

+ /
;

/ 0
}

1 2
} ˇ(
ÇC:\Users\VadymKorzh\Documents\source\mentoring\06-code-quality\task\MessageBus\MessageBus.AzureServiceBus\AzureServiceBusClient.cs
	namespace 	

MessageBus
 
. 
AzureServiceBus $
;$ %
public 
class !
AzureServiceBusClient "
:# $
IMessageBusClient% 6
,6 7
IAsyncDisposable8 H
{		 
private

 
readonly

 
ServiceBusClient

 %

_sdkClient

& 0
;

0 1
private 
readonly .
"AzureServiceBusClientConfiguration 7
_configuration8 F
;F G
private 
readonly 
ILoggerFactory #
_loggerFactory$ 2
;2 3
private !
AzureServiceBusSender !
?! "
_sender# *
;* +
private #
AzureServiceBusReceiver #
?# $
	_receiver% .
;. /
public 
!
AzureServiceBusClient  
(  !.
"AzureServiceBusClientConfiguration! C
configurationD Q
,Q R
ILoggerFactoryS a
?a b
loggerFactoryc p
=q r
nulls w
)w x
{ 

_sdkClient 
= 
configuration "
." #
ConnectionString# 3
is4 6
not7 :
null; ?
? 
new 
ServiceBusClient "
(" #
configuration# 0
.0 1
ConnectionString1 A
)A B
: 
new 
ServiceBusClient "
(" #
configuration# 0
.0 1#
FullyQualifiedNamespace1 H
,H I
configurationJ W
.W X

CredentialX b
,b c
new #
ServiceBusClientOptions +
{ 
TransportType !
=" ##
ServiceBusTransportType$ ;
.; <
AmqpWebSockets< J
} 
) 
; 
_configuration 
= 
configuration &
;& '
_loggerFactory 
= 
loggerFactory &
??' )
NullLoggerFactory* ;
.; <
Instance< D
;D E
} 
public 

IMessageBusSender 
CreateSender )
() *
)* +
{ 
if   

(   
_sender   
==   
null   
)   
{!! 	
ServiceBusSender"" 
sender"" #
=""$ %

_sdkClient""& 0
.""0 1
CreateSender""1 =
(""= >
_configuration""> L
.""L M
ProductUpdateQueue""M _
)""_ `
;""` a
_sender## 
=## 
new## !
AzureServiceBusSender## /
(##/ 0
sender##0 6
,##6 7
_loggerFactory##8 F
.##F G
CreateLogger##G S
<##S T!
AzureServiceBusSender##T i
>##i j
(##j k
)##k l
)##l m
;##m n
}$$ 	
return&& 
_sender&& 
;&& 
}'' 
public)) 

IMessageBusReceiver)) 
CreateReceiver)) -
())- .
))). /
{** 
if++ 

(++ 
	_receiver++ 
==++ 
null++ 
)++ 
{,, 	
ServiceBusReceiver-- 
receiver-- '
=--( )

_sdkClient--* 4
.--4 5
CreateReceiver--5 C
(--C D
_configuration--D R
.--R S
ProductUpdateQueue--S e
)--e f
;--f g
ServiceBusSender.. 
retrySender.. (
=..) *

_sdkClient..+ 5
...5 6
CreateSender..6 B
(..B C
_configuration..C Q
...Q R
ProductUpdateQueue..R d
)..d e
;..e f
	_receiver// 
=// 
new// #
AzureServiceBusReceiver// 3
(//3 4
receiver//4 <
,//< =
retrySender//> I
)//I J
;//J K
}00 	
return22 
	_receiver22 
;22 
}33 
public55 

async55 
	ValueTask55 
DisposeAsync55 '
(55' (
)55( )
{66 
if77 

(77 
_sender77 
!=77 
null77 
)77 
{88 	
await99 
_sender99 
.99 
DisposeAsync99 &
(99& '
)99' (
;99( )
}:: 	
if<< 

(<< 
	_receiver<< 
!=<< 
null<< 
)<< 
{== 	
await>> 
	_receiver>> 
.>> 
DisposeAsync>> (
(>>( )
)>>) *
;>>* +
}?? 	
awaitAA 

_sdkClientAA 
.AA 
DisposeAsyncAA %
(AA% &
)AA& '
;AA' (
GCCC 

.CC
 
SuppressFinalizeCC 
(CC 
thisCC  
)CC  !
;CC! "
}DD 
}EE 