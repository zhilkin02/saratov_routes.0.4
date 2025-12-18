; ModuleID = 'obj\Debug\130\android\marshal_methods.x86_64.ll'
source_filename = "obj\Debug\130\android\marshal_methods.x86_64.ll"
target datalayout = "e-m:e-p270:32:32-p271:32:32-p272:64:64-i64:64-f80:128-n8:16:32:64-S128"
target triple = "x86_64-unknown-linux-android"


%struct.MonoImage = type opaque

%struct.MonoClass = type opaque

%struct.MarshalMethodsManagedClass = type {
	i32,; uint32_t token
	%struct.MonoClass*; MonoClass* klass
}

%struct.MarshalMethodName = type {
	i64,; uint64_t id
	i8*; char* name
}

%class._JNIEnv = type opaque

%class._jobject = type {
	i8; uint8_t b
}

%class._jclass = type {
	i8; uint8_t b
}

%class._jstring = type {
	i8; uint8_t b
}

%class._jthrowable = type {
	i8; uint8_t b
}

%class._jarray = type {
	i8; uint8_t b
}

%class._jobjectArray = type {
	i8; uint8_t b
}

%class._jbooleanArray = type {
	i8; uint8_t b
}

%class._jbyteArray = type {
	i8; uint8_t b
}

%class._jcharArray = type {
	i8; uint8_t b
}

%class._jshortArray = type {
	i8; uint8_t b
}

%class._jintArray = type {
	i8; uint8_t b
}

%class._jlongArray = type {
	i8; uint8_t b
}

%class._jfloatArray = type {
	i8; uint8_t b
}

%class._jdoubleArray = type {
	i8; uint8_t b
}

; assembly_image_cache
@assembly_image_cache = local_unnamed_addr global [0 x %struct.MonoImage*] zeroinitializer, align 8
; Each entry maps hash of an assembly name to an index into the `assembly_image_cache` array
@assembly_image_cache_hashes = local_unnamed_addr constant [234 x i64] [
	i64 24362543149721218, ; 0: Xamarin.AndroidX.DynamicAnimation => 0x568d9a9a43a682 => 66
	i64 120698629574877762, ; 1: Mono.Android => 0x1accec39cafe242 => 14
	i64 210515253464952879, ; 2: Xamarin.AndroidX.Collection.dll => 0x2ebe681f694702f => 56
	i64 232391251801502327, ; 3: Xamarin.AndroidX.SavedState.dll => 0x3399e9cbc897277 => 88
	i64 295915112840604065, ; 4: Xamarin.AndroidX.SlidingPaneLayout => 0x41b4d3a3088a9a1 => 89
	i64 464346026994987652, ; 5: System.Reactive.dll => 0x671b04057e67284 => 37
	i64 634308326490598313, ; 6: Xamarin.AndroidX.Lifecycle.Runtime.dll => 0x8cd840fee8b6ba9 => 75
	i64 702024105029695270, ; 7: System.Drawing.Common => 0x9be17343c0e7726 => 108
	i64 720058930071658100, ; 8: Xamarin.AndroidX.Legacy.Support.Core.UI => 0x9fe29c82844de74 => 69
	i64 870603111519317375, ; 9: SQLitePCLRaw.lib.e_sqlite3.android => 0xc1500ead2756d7f => 21
	i64 872800313462103108, ; 10: Xamarin.AndroidX.DrawerLayout => 0xc1ccf42c3c21c44 => 65
	i64 940822596282819491, ; 11: System.Transactions => 0xd0e792aa81923a3 => 106
	i64 996343623809489702, ; 12: Xamarin.Forms.Platform => 0xdd3b93f3b63db26 => 101
	i64 1000557547492888992, ; 13: Mono.Security.dll => 0xde2b1c9cba651a0 => 116
	i64 1120440138749646132, ; 14: Xamarin.Google.Android.Material.dll => 0xf8c9a5eae431534 => 103
	i64 1301485588176585670, ; 15: SQLitePCLRaw.core => 0x120fce3f338e43c6 => 20
	i64 1315114680217950157, ; 16: Xamarin.AndroidX.Arch.Core.Common.dll => 0x124039d5794ad7cd => 51
	i64 1425944114962822056, ; 17: System.Runtime.Serialization.dll => 0x13c9f89e19eaf3a8 => 4
	i64 1518315023656898250, ; 18: SQLitePCLRaw.provider.e_sqlite3 => 0x151223783a354eca => 22
	i64 1624659445732251991, ; 19: Xamarin.AndroidX.AppCompat.AppCompatResources.dll => 0x168bf32877da9957 => 49
	i64 1628611045998245443, ; 20: Xamarin.AndroidX.Lifecycle.ViewModelSavedState.dll => 0x1699fd1e1a00b643 => 77
	i64 1636321030536304333, ; 21: Xamarin.AndroidX.Legacy.Support.Core.Utils.dll => 0x16b5614ec39e16cd => 70
	i64 1731380447121279447, ; 22: Newtonsoft.Json => 0x18071957e9b889d7 => 16
	i64 1743969030606105336, ; 23: System.Memory.dll => 0x1833d297e88f2af8 => 34
	i64 1795316252682057001, ; 24: Xamarin.AndroidX.AppCompat.dll => 0x18ea3e9eac997529 => 50
	i64 1836611346387731153, ; 25: Xamarin.AndroidX.SavedState => 0x197cf449ebe482d1 => 88
	i64 1865037103900624886, ; 26: Microsoft.Bcl.AsyncInterfaces => 0x19e1f15d56eb87f6 => 7
	i64 1875917498431009007, ; 27: Xamarin.AndroidX.Annotation.dll => 0x1a08990699eb70ef => 47
	i64 1981742497975770890, ; 28: Xamarin.AndroidX.Lifecycle.ViewModel.dll => 0x1b80904d5c241f0a => 76
	i64 2040001226662520565, ; 29: System.Threading.Tasks.Extensions.dll => 0x1c4f8a4ea894a6f5 => 114
	i64 2133195048986300728, ; 30: Newtonsoft.Json.dll => 0x1d9aa1984b735138 => 16
	i64 2136356949452311481, ; 31: Xamarin.AndroidX.MultiDex.dll => 0x1da5dd539d8acbb9 => 81
	i64 2152408820173588167, ; 32: Supabase.Functions.dll => 0x1ddee46b01dd46c7 => 25
	i64 2165725771938924357, ; 33: Xamarin.AndroidX.Browser => 0x1e0e341d75540745 => 54
	i64 2262844636196693701, ; 34: Xamarin.AndroidX.DrawerLayout.dll => 0x1f673d352266e6c5 => 65
	i64 2284400282711631002, ; 35: System.Web.Services => 0x1fb3d1f42fd4249a => 112
	i64 2329709569556905518, ; 36: Xamarin.AndroidX.Lifecycle.LiveData.Core.dll => 0x2054ca829b447e2e => 73
	i64 2335503487726329082, ; 37: System.Text.Encodings.Web => 0x2069600c4d9d1cfa => 40
	i64 2337758774805907496, ; 38: System.Runtime.CompilerServices.Unsafe => 0x207163383edbc828 => 38
	i64 2470498323731680442, ; 39: Xamarin.AndroidX.CoordinatorLayout => 0x2248f922dc398cba => 60
	i64 2479423007379663237, ; 40: Xamarin.AndroidX.VectorDrawable.Animated.dll => 0x2268ae16b2cba985 => 93
	i64 2497223385847772520, ; 41: System.Runtime => 0x22a7eb7046413568 => 39
	i64 2547086958574651984, ; 42: Xamarin.AndroidX.Activity.dll => 0x2359121801df4a50 => 46
	i64 2592350477072141967, ; 43: System.Xml.dll => 0x23f9e10627330e8f => 43
	i64 2612152650457191105, ; 44: Microsoft.IdentityModel.Tokens.dll => 0x24403afeed9892c1 => 12
	i64 2624866290265602282, ; 45: mscorlib.dll => 0x246d65fbde2db8ea => 15
	i64 2694427813909235223, ; 46: Xamarin.AndroidX.Preference.dll => 0x256487d230fe0617 => 85
	i64 2783046991838674048, ; 47: System.Runtime.CompilerServices.Unsafe.dll => 0x269f5e7e6dc37c80 => 38
	i64 2789714023057451704, ; 48: Microsoft.IdentityModel.JsonWebTokens.dll => 0x26b70e1f9943eab8 => 10
	i64 2926123043691605432, ; 49: Websocket.Client.dll => 0x289bad67ac52adb8 => 45
	i64 2960931600190307745, ; 50: Xamarin.Forms.Core => 0x2917579a49927da1 => 99
	i64 3017704767998173186, ; 51: Xamarin.Google.Android.Material => 0x29e10a7f7d88a002 => 103
	i64 3289520064315143713, ; 52: Xamarin.AndroidX.Lifecycle.Common => 0x2da6b911e3063621 => 72
	i64 3303437397778967116, ; 53: Xamarin.AndroidX.Annotation.Experimental => 0x2dd82acf985b2a4c => 48
	i64 3311221304742556517, ; 54: System.Numerics.Vectors.dll => 0x2df3d23ba9e2b365 => 36
	i64 3402534845034375023, ; 55: System.IdentityModel.Tokens.Jwt.dll => 0x2f383b6a0629a76f => 33
	i64 3493805808809882663, ; 56: Xamarin.AndroidX.Tracing.Tracing.dll => 0x307c7ddf444f3427 => 91
	i64 3522470458906976663, ; 57: Xamarin.AndroidX.SwipeRefreshLayout => 0x30e2543832f52197 => 90
	i64 3531994851595924923, ; 58: System.Numerics => 0x31042a9aade235bb => 35
	i64 3571415421602489686, ; 59: System.Runtime.dll => 0x319037675df7e556 => 39
	i64 3716579019761409177, ; 60: netstandard.dll => 0x3393f0ed5c8c5c99 => 1
	i64 3727469159507183293, ; 61: Xamarin.AndroidX.RecyclerView => 0x33baa1739ba646bd => 87
	i64 3772598417116884899, ; 62: Xamarin.AndroidX.DynamicAnimation.dll => 0x345af645b473efa3 => 66
	i64 3966267475168208030, ; 63: System.Memory => 0x370b03412596249e => 34
	i64 4084167866418059728, ; 64: Supabase.Postgrest.dll => 0x38ade10920e9d9d0 => 27
	i64 4337444564132831293, ; 65: SQLitePCLRaw.batteries_v2.dll => 0x3c31b2d9ae16203d => 19
	i64 4525561845656915374, ; 66: System.ServiceModel.Internals => 0x3ece06856b710dae => 113
	i64 4636684751163556186, ; 67: Xamarin.AndroidX.VersionedParcelable.dll => 0x4058d0370893015a => 95
	i64 4782108999019072045, ; 68: Xamarin.AndroidX.AsyncLayoutInflater.dll => 0x425d76cc43bb0a2d => 53
	i64 4794310189461587505, ; 69: Xamarin.AndroidX.Activity => 0x4288cfb749e4c631 => 46
	i64 4795410492532947900, ; 70: Xamarin.AndroidX.SwipeRefreshLayout.dll => 0x428cb86f8f9b7bbc => 90
	i64 5142919913060024034, ; 71: Xamarin.Forms.Platform.Android.dll => 0x475f52699e39bee2 => 100
	i64 5203618020066742981, ; 72: Xamarin.Essentials => 0x4836f704f0e652c5 => 98
	i64 5205316157927637098, ; 73: Xamarin.AndroidX.LocalBroadcastManager => 0x483cff7778e0c06a => 79
	i64 5348796042099802469, ; 74: Xamarin.AndroidX.Media => 0x4a3abda9415fc165 => 80
	i64 5376510917114486089, ; 75: Xamarin.AndroidX.VectorDrawable.Animated => 0x4a9d3431719e5d49 => 93
	i64 5408338804355907810, ; 76: Xamarin.AndroidX.Transition => 0x4b0e477cea9840e2 => 92
	i64 5451019430259338467, ; 77: Xamarin.AndroidX.ConstraintLayout.dll => 0x4ba5e94a845c2ce3 => 59
	i64 5507995362134886206, ; 78: System.Core.dll => 0x4c705499688c873e => 31
	i64 5692067934154308417, ; 79: Xamarin.AndroidX.ViewPager2.dll => 0x4efe49a0d4a8bb41 => 97
	i64 5748194408492950188, ; 80: Supabase.Storage.dll => 0x4fc5b05bfa1be2ac => 29
	i64 5757522595884336624, ; 81: Xamarin.AndroidX.Concurrent.Futures.dll => 0x4fe6d44bd9f885f0 => 57
	i64 5814345312393086621, ; 82: Xamarin.AndroidX.Preference => 0x50b0b44182a5c69d => 85
	i64 5896680224035167651, ; 83: Xamarin.AndroidX.Lifecycle.LiveData.dll => 0x51d5376bfbafdda3 => 74
	i64 6085203216496545422, ; 84: Xamarin.Forms.Platform.dll => 0x5472fc15a9574e8e => 101
	i64 6086316965293125504, ; 85: FormsViewGroup.dll => 0x5476f10882baef80 => 5
	i64 6183170893902868313, ; 86: SQLitePCLRaw.batteries_v2 => 0x55cf092b0c9d6f59 => 19
	i64 6222399776351216807, ; 87: System.Text.Json.dll => 0x565a67a0ffe264a7 => 41
	i64 6319713645133255417, ; 88: Xamarin.AndroidX.Lifecycle.Runtime => 0x57b42213b45b52f9 => 75
	i64 6401687960814735282, ; 89: Xamarin.AndroidX.Lifecycle.LiveData.Core => 0x58d75d486341cfb2 => 73
	i64 6504860066809920875, ; 90: Xamarin.AndroidX.Browser.dll => 0x5a45e7c43bd43d6b => 54
	i64 6548213210057960872, ; 91: Xamarin.AndroidX.CustomView.dll => 0x5adfed387b066da8 => 63
	i64 6591024623626361694, ; 92: System.Web.Services.dll => 0x5b7805f9751a1b5e => 112
	i64 6659513131007730089, ; 93: Xamarin.AndroidX.Legacy.Support.Core.UI.dll => 0x5c6b57e8b6c3e1a9 => 69
	i64 6724398223859243234, ; 94: Supabase.Postgrest => 0x5d51dc8ea565d8e2 => 27
	i64 6876862101832370452, ; 95: System.Xml.Linq => 0x5f6f85a57d108914 => 44
	i64 6894844156784520562, ; 96: System.Numerics.Vectors => 0x5faf683aead1ad72 => 36
	i64 7036436454368433159, ; 97: Xamarin.AndroidX.Legacy.Support.V4.dll => 0x61a671acb33d5407 => 71
	i64 7103753931438454322, ; 98: Xamarin.AndroidX.Interpolator.dll => 0x62959a90372c7632 => 68
	i64 7141577505875122296, ; 99: System.Runtime.InteropServices.WindowsRuntime.dll => 0x631bfae7659b5878 => 2
	i64 7488575175965059935, ; 100: System.Xml.Linq.dll => 0x67ecc3724534ab5f => 44
	i64 7496222613193209122, ; 101: System.IdentityModel.Tokens.Jwt => 0x6807eec000a1b522 => 33
	i64 7602111570124318452, ; 102: System.Reactive => 0x698020320025a6f4 => 37
	i64 7635363394907363464, ; 103: Xamarin.Forms.Core.dll => 0x69f6428dc4795888 => 99
	i64 7637365915383206639, ; 104: Xamarin.Essentials.dll => 0x69fd5fd5e61792ef => 98
	i64 7654504624184590948, ; 105: System.Net.Http => 0x6a3a4366801b8264 => 3
	i64 7735176074855944702, ; 106: Microsoft.CSharp => 0x6b58dda848e391fe => 8
	i64 7820441508502274321, ; 107: System.Data => 0x6c87ca1e14ff8111 => 105
	i64 7836164640616011524, ; 108: Xamarin.AndroidX.AppCompat.AppCompatResources => 0x6cbfa6390d64d704 => 49
	i64 7868980864444657808, ; 109: Supabase.Realtime.dll => 0x6d343c679191f090 => 28
	i64 8044118961405839122, ; 110: System.ComponentModel.Composition => 0x6fa2739369944712 => 111
	i64 8083354569033831015, ; 111: Xamarin.AndroidX.Lifecycle.Common.dll => 0x702dd82730cad267 => 72
	i64 8103644804370223335, ; 112: System.Data.DataSetExtensions.dll => 0x7075ee03be6d50e7 => 107
	i64 8167236081217502503, ; 113: Java.Interop.dll => 0x7157d9f1a9b8fd27 => 6
	i64 8398329775253868912, ; 114: Xamarin.AndroidX.ConstraintLayout.Core.dll => 0x748cdc6f3097d170 => 58
	i64 8400357532724379117, ; 115: Xamarin.AndroidX.Navigation.UI.dll => 0x749410ab44503ded => 84
	i64 8601935802264776013, ; 116: Xamarin.AndroidX.Transition.dll => 0x7760370982b4ed4d => 92
	i64 8626175481042262068, ; 117: Java.Interop => 0x77b654e585b55834 => 6
	i64 8638972117149407195, ; 118: Microsoft.CSharp.dll => 0x77e3cb5e8b31d7db => 8
	i64 8639588376636138208, ; 119: Xamarin.AndroidX.Navigation.Runtime => 0x77e5fbdaa2fda2e0 => 83
	i64 8684531736582871431, ; 120: System.IO.Compression.FileSystem => 0x7885a79a0fa0d987 => 110
	i64 8758604146903086415, ; 121: Supabase.Realtime => 0x798cd011086bf54f => 28
	i64 8784501773082825079, ; 122: SaratovRoutes.Android.dll => 0x79e8d1d201641177 => 0
	i64 9312692141327339315, ; 123: Xamarin.AndroidX.ViewPager2 => 0x813d54296a634f33 => 97
	i64 9324707631942237306, ; 124: Xamarin.AndroidX.AppCompat => 0x8168042fd44a7c7a => 50
	i64 9427266486299436557, ; 125: Microsoft.IdentityModel.Logging.dll => 0x82d460ebe6d2a60d => 11
	i64 9662334977499516867, ; 126: System.Numerics.dll => 0x8617827802b0cfc3 => 35
	i64 9678050649315576968, ; 127: Xamarin.AndroidX.CoordinatorLayout.dll => 0x864f57c9feb18c88 => 60
	i64 9711637524876806384, ; 128: Xamarin.AndroidX.Media.dll => 0x86c6aadfd9a2c8f0 => 80
	i64 9808709177481450983, ; 129: Mono.Android.dll => 0x881f890734e555e7 => 14
	i64 9825649861376906464, ; 130: Xamarin.AndroidX.Concurrent.Futures => 0x885bb87d8abc94e0 => 57
	i64 9834056768316610435, ; 131: System.Transactions.dll => 0x8879968718899783 => 106
	i64 9998632235833408227, ; 132: Mono.Security => 0x8ac2470b209ebae3 => 116
	i64 10038780035334861115, ; 133: System.Net.Http.dll => 0x8b50e941206af13b => 3
	i64 10229024438826829339, ; 134: Xamarin.AndroidX.CustomView => 0x8df4cb880b10061b => 63
	i64 10347464889647514442, ; 135: Supabase.Gotrue => 0x8f99947e7144434a => 26
	i64 10376576884623852283, ; 136: Xamarin.AndroidX.Tracing.Tracing => 0x900101b2f888c2fb => 91
	i64 10430153318873392755, ; 137: Xamarin.AndroidX.Core => 0x90bf592ea44f6673 => 61
	i64 10447083246144586668, ; 138: Microsoft.Bcl.AsyncInterfaces.dll => 0x90fb7edc816203ac => 7
	i64 10847732767863316357, ; 139: Xamarin.AndroidX.Arch.Core.Common => 0x968ae37a86db9f85 => 51
	i64 11023048688141570732, ; 140: System.Core => 0x98f9bc61168392ac => 31
	i64 11037814507248023548, ; 141: System.Xml => 0x992e31d0412bf7fc => 43
	i64 11162124722117608902, ; 142: Xamarin.AndroidX.ViewPager => 0x9ae7d54b986d05c6 => 96
	i64 11340910727871153756, ; 143: Xamarin.AndroidX.CursorAdapter => 0x9d630238642d465c => 62
	i64 11392833485892708388, ; 144: Xamarin.AndroidX.Print.dll => 0x9e1b79b18fcf6824 => 86
	i64 11517440453979132662, ; 145: Microsoft.IdentityModel.Abstractions.dll => 0x9fd62b122523d2f6 => 9
	i64 11529969570048099689, ; 146: Xamarin.AndroidX.ViewPager.dll => 0xa002ae3c4dc7c569 => 96
	i64 11578238080964724296, ; 147: Xamarin.AndroidX.Legacy.Support.V4 => 0xa0ae2a30c4cd8648 => 71
	i64 11580057168383206117, ; 148: Xamarin.AndroidX.Annotation => 0xa0b4a0a4103262e5 => 47
	i64 11597940890313164233, ; 149: netstandard => 0xa0f429ca8d1805c9 => 1
	i64 11624918327021906655, ; 150: SaratovRoutes.dll => 0xa15401a08111aadf => 17
	i64 11672361001936329215, ; 151: Xamarin.AndroidX.Interpolator => 0xa1fc8e7d0a8999ff => 68
	i64 11739066727115742305, ; 152: SQLite-net.dll => 0xa2e98afdf8575c61 => 18
	i64 11806260347154423189, ; 153: SQLite-net => 0xa3d8433bc5eb5d95 => 18
	i64 11868377108928577036, ; 154: MimeMapping.dll => 0xa4b4f2196610be0c => 13
	i64 12102847907131387746, ; 155: System.Buffers => 0xa7f5f40c43256f62 => 30
	i64 12137774235383566651, ; 156: Xamarin.AndroidX.VectorDrawable => 0xa872095bbfed113b => 94
	i64 12145679461940342714, ; 157: System.Text.Json => 0xa88e1f1ebcb62fba => 41
	i64 12279246230491828964, ; 158: SQLitePCLRaw.provider.e_sqlite3.dll => 0xaa68a5636e0512e4 => 22
	i64 12439275739440478309, ; 159: Microsoft.IdentityModel.JsonWebTokens => 0xaca12f61007bf865 => 10
	i64 12451044538927396471, ; 160: Xamarin.AndroidX.Fragment.dll => 0xaccaff0a2955b677 => 67
	i64 12466513435562512481, ; 161: Xamarin.AndroidX.Loader.dll => 0xad01f3eb52569061 => 78
	i64 12487638416075308985, ; 162: Xamarin.AndroidX.DocumentFile.dll => 0xad4d00fa21b0bfb9 => 64
	i64 12538491095302438457, ; 163: Xamarin.AndroidX.CardView.dll => 0xae01ab382ae67e39 => 55
	i64 12550732019250633519, ; 164: System.IO.Compression => 0xae2d28465e8e1b2f => 109
	i64 12700543734426720211, ; 165: Xamarin.AndroidX.Collection => 0xb041653c70d157d3 => 56
	i64 12808066478489537992, ; 166: Websocket.Client => 0xb1bf649a25f50dc8 => 45
	i64 12888876061296924636, ; 167: Supabase.Core.dll => 0xb2de7c7d53a397dc => 23
	i64 12963446364377008305, ; 168: System.Drawing.Common.dll => 0xb3e769c8fd8548b1 => 108
	i64 13310112861600168646, ; 169: Supabase.Storage => 0xb8b70520ac093ac6 => 29
	i64 13370592475155966277, ; 170: System.Runtime.Serialization => 0xb98de304062ea945 => 4
	i64 13401370062847626945, ; 171: Xamarin.AndroidX.VectorDrawable.dll => 0xb9fb3b1193964ec1 => 94
	i64 13404347523447273790, ; 172: Xamarin.AndroidX.ConstraintLayout.Core => 0xba05cf0da4f6393e => 58
	i64 13454009404024712428, ; 173: Xamarin.Google.Guava.ListenableFuture => 0xbab63e4543a86cec => 104
	i64 13491513212026656886, ; 174: Xamarin.AndroidX.Arch.Core.Runtime.dll => 0xbb3b7bc905569876 => 52
	i64 13572454107664307259, ; 175: Xamarin.AndroidX.RecyclerView.dll => 0xbc5b0b19d99f543b => 87
	i64 13647894001087880694, ; 176: System.Data.dll => 0xbd670f48cb071df6 => 105
	i64 13959074834287824816, ; 177: Xamarin.AndroidX.Fragment => 0xc1b8989a7ad20fb0 => 67
	i64 13967638549803255703, ; 178: Xamarin.Forms.Platform.Android => 0xc1d70541e0134797 => 100
	i64 14124974489674258913, ; 179: Xamarin.AndroidX.CardView => 0xc405fd76067d19e1 => 55
	i64 14172845254133543601, ; 180: Xamarin.AndroidX.MultiDex => 0xc4b00faaed35f2b1 => 81
	i64 14212104595480609394, ; 181: System.Security.Cryptography.Cng.dll => 0xc53b89d4a4518272 => 115
	i64 14261073672896646636, ; 182: Xamarin.AndroidX.Print => 0xc5e982f274ae0dec => 86
	i64 14486659737292545672, ; 183: Xamarin.AndroidX.Lifecycle.LiveData => 0xc90af44707469e88 => 74
	i64 14551742072151931844, ; 184: System.Text.Encodings.Web.dll => 0xc9f22c50f1b8fbc4 => 40
	i64 14625816794512409936, ; 185: Supabase.Gotrue.dll => 0xcaf956e23adac550 => 26
	i64 14644440854989303794, ; 186: Xamarin.AndroidX.LocalBroadcastManager.dll => 0xcb3b815e37daeff2 => 79
	i64 14744453227118192070, ; 187: MimeMapping => 0xcc9ed21731bde5c6 => 13
	i64 14792063746108907174, ; 188: Xamarin.Google.Guava.ListenableFuture.dll => 0xcd47f79af9c15ea6 => 104
	i64 14852515768018889994, ; 189: Xamarin.AndroidX.CursorAdapter.dll => 0xce1ebc6625a76d0a => 62
	i64 14987728460634540364, ; 190: System.IO.Compression.dll => 0xcfff1ba06622494c => 109
	i64 14988210264188246988, ; 191: Xamarin.AndroidX.DocumentFile => 0xd000d1d307cddbcc => 64
	i64 15020628440992812963, ; 192: SaratovRoutes.Android => 0xd073fdfc00818fa3 => 0
	i64 15138356091203993725, ; 193: Microsoft.IdentityModel.Abstractions => 0xd2163ea89395c07d => 9
	i64 15154054061132759083, ; 194: Supabase => 0xd24e03e104e2402b => 24
	i64 15370334346939861994, ; 195: Xamarin.AndroidX.Core.dll => 0xd54e65a72c560bea => 61
	i64 15582737692548360875, ; 196: Xamarin.AndroidX.Lifecycle.ViewModelSavedState => 0xd841015ed86f6aab => 77
	i64 15609085926864131306, ; 197: System.dll => 0xd89e9cf3334914ea => 32
	i64 15777549416145007739, ; 198: Xamarin.AndroidX.SlidingPaneLayout.dll => 0xdaf51d99d77eb47b => 89
	i64 15810740023422282496, ; 199: Xamarin.Forms.Xaml => 0xdb6b08484c22eb00 => 102
	i64 15847085070278954535, ; 200: System.Threading.Channels.dll => 0xdbec27e8f35f8e27 => 42
	i64 15937190497610202713, ; 201: System.Security.Cryptography.Cng => 0xdd2c465197c97e59 => 115
	i64 15963349826457351533, ; 202: System.Threading.Tasks.Extensions => 0xdd893616f748b56d => 114
	i64 16154507427712707110, ; 203: System => 0xe03056ea4e39aa26 => 32
	i64 16565028646146589191, ; 204: System.ComponentModel.Composition.dll => 0xe5e2cdc9d3bcc207 => 111
	i64 16621146507174665210, ; 205: Xamarin.AndroidX.ConstraintLayout => 0xe6aa2caf87dedbfa => 59
	i64 16677317093839702854, ; 206: Xamarin.AndroidX.Navigation.UI => 0xe771bb8960dd8b46 => 84
	i64 16755018182064898362, ; 207: SQLitePCLRaw.core.dll => 0xe885c843c330813a => 20
	i64 16822611501064131242, ; 208: System.Data.DataSetExtensions => 0xe975ec07bb5412aa => 107
	i64 16833383113903931215, ; 209: mscorlib => 0xe99c30c1484d7f4f => 15
	i64 16866861824412579935, ; 210: System.Runtime.InteropServices.WindowsRuntime => 0xea132176ffb5785f => 2
	i64 17024911836938395553, ; 211: Xamarin.AndroidX.Annotation.Experimental.dll => 0xec44a31d250e5fa1 => 48
	i64 17031351772568316411, ; 212: Xamarin.AndroidX.Navigation.Common.dll => 0xec5b843380a769fb => 82
	i64 17037200463775726619, ; 213: Xamarin.AndroidX.Legacy.Support.Core.Utils => 0xec704b8e0a78fc1b => 70
	i64 17118171214553292978, ; 214: System.Threading.Channels => 0xed8ff6060fc420b2 => 42
	i64 17137864900836977098, ; 215: Microsoft.IdentityModel.Tokens => 0xedd5ed53b705e9ca => 12
	i64 17532862945552997594, ; 216: SaratovRoutes => 0xf3513df4b54b9cda => 17
	i64 17544493274320527064, ; 217: Xamarin.AndroidX.AsyncLayoutInflater => 0xf37a8fada41aded8 => 53
	i64 17576078694130054946, ; 218: Supabase.dll => 0xf3eac67343eef722 => 24
	i64 17704177640604968747, ; 219: Xamarin.AndroidX.Loader => 0xf5b1dfc36cac272b => 78
	i64 17710060891934109755, ; 220: Xamarin.AndroidX.Lifecycle.ViewModel => 0xf5c6c68c9e45303b => 76
	i64 17790600151040787804, ; 221: Microsoft.IdentityModel.Logging => 0xf6e4e89427cc055c => 11
	i64 17838668724098252521, ; 222: System.Buffers.dll => 0xf78faeb0f5bf3ee9 => 30
	i64 17882897186074144999, ; 223: FormsViewGroup => 0xf82cd03e3ac830e7 => 5
	i64 17892495832318972303, ; 224: Xamarin.Forms.Xaml.dll => 0xf84eea293687918f => 102
	i64 17928294245072900555, ; 225: System.IO.Compression.FileSystem.dll => 0xf8ce18a0b24011cb => 110
	i64 18099689198537119569, ; 226: Supabase.Functions => 0xfb2f036e07c79751 => 25
	i64 18116111925905154859, ; 227: Xamarin.AndroidX.Arch.Core.Runtime => 0xfb695bd036cb632b => 52
	i64 18121036031235206392, ; 228: Xamarin.AndroidX.Navigation.Common => 0xfb7ada42d3d42cf8 => 82
	i64 18129453464017766560, ; 229: System.ServiceModel.Internals.dll => 0xfb98c1df1ec108a0 => 113
	i64 18226465428055663763, ; 230: Supabase.Core => 0xfcf169bd26322493 => 23
	i64 18305135509493619199, ; 231: Xamarin.AndroidX.Navigation.Runtime.dll => 0xfe08e7c2d8c199ff => 83
	i64 18370042311372477656, ; 232: SQLitePCLRaw.lib.e_sqlite3.android.dll => 0xfeef80274e4094d8 => 21
	i64 18380184030268848184 ; 233: Xamarin.AndroidX.VersionedParcelable => 0xff1387fe3e7b7838 => 95
], align 16
@assembly_image_cache_indices = local_unnamed_addr constant [234 x i32] [
	i32 66, i32 14, i32 56, i32 88, i32 89, i32 37, i32 75, i32 108, ; 0..7
	i32 69, i32 21, i32 65, i32 106, i32 101, i32 116, i32 103, i32 20, ; 8..15
	i32 51, i32 4, i32 22, i32 49, i32 77, i32 70, i32 16, i32 34, ; 16..23
	i32 50, i32 88, i32 7, i32 47, i32 76, i32 114, i32 16, i32 81, ; 24..31
	i32 25, i32 54, i32 65, i32 112, i32 73, i32 40, i32 38, i32 60, ; 32..39
	i32 93, i32 39, i32 46, i32 43, i32 12, i32 15, i32 85, i32 38, ; 40..47
	i32 10, i32 45, i32 99, i32 103, i32 72, i32 48, i32 36, i32 33, ; 48..55
	i32 91, i32 90, i32 35, i32 39, i32 1, i32 87, i32 66, i32 34, ; 56..63
	i32 27, i32 19, i32 113, i32 95, i32 53, i32 46, i32 90, i32 100, ; 64..71
	i32 98, i32 79, i32 80, i32 93, i32 92, i32 59, i32 31, i32 97, ; 72..79
	i32 29, i32 57, i32 85, i32 74, i32 101, i32 5, i32 19, i32 41, ; 80..87
	i32 75, i32 73, i32 54, i32 63, i32 112, i32 69, i32 27, i32 44, ; 88..95
	i32 36, i32 71, i32 68, i32 2, i32 44, i32 33, i32 37, i32 99, ; 96..103
	i32 98, i32 3, i32 8, i32 105, i32 49, i32 28, i32 111, i32 72, ; 104..111
	i32 107, i32 6, i32 58, i32 84, i32 92, i32 6, i32 8, i32 83, ; 112..119
	i32 110, i32 28, i32 0, i32 97, i32 50, i32 11, i32 35, i32 60, ; 120..127
	i32 80, i32 14, i32 57, i32 106, i32 116, i32 3, i32 63, i32 26, ; 128..135
	i32 91, i32 61, i32 7, i32 51, i32 31, i32 43, i32 96, i32 62, ; 136..143
	i32 86, i32 9, i32 96, i32 71, i32 47, i32 1, i32 17, i32 68, ; 144..151
	i32 18, i32 18, i32 13, i32 30, i32 94, i32 41, i32 22, i32 10, ; 152..159
	i32 67, i32 78, i32 64, i32 55, i32 109, i32 56, i32 45, i32 23, ; 160..167
	i32 108, i32 29, i32 4, i32 94, i32 58, i32 104, i32 52, i32 87, ; 168..175
	i32 105, i32 67, i32 100, i32 55, i32 81, i32 115, i32 86, i32 74, ; 176..183
	i32 40, i32 26, i32 79, i32 13, i32 104, i32 62, i32 109, i32 64, ; 184..191
	i32 0, i32 9, i32 24, i32 61, i32 77, i32 32, i32 89, i32 102, ; 192..199
	i32 42, i32 115, i32 114, i32 32, i32 111, i32 59, i32 84, i32 20, ; 200..207
	i32 107, i32 15, i32 2, i32 48, i32 82, i32 70, i32 42, i32 12, ; 208..215
	i32 17, i32 53, i32 24, i32 78, i32 76, i32 11, i32 30, i32 5, ; 216..223
	i32 102, i32 110, i32 25, i32 52, i32 82, i32 113, i32 23, i32 83, ; 224..231
	i32 21, i32 95 ; 232..233
], align 16

@marshal_methods_number_of_classes = local_unnamed_addr constant i32 0, align 4

; marshal_methods_class_cache
@marshal_methods_class_cache = global [0 x %struct.MarshalMethodsManagedClass] [
], align 8; end of 'marshal_methods_class_cache' array


@get_function_pointer = internal unnamed_addr global void (i32, i32, i32, i8**)* null, align 8

; Function attributes: "frame-pointer"="none" "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" "target-cpu"="x86-64" "target-features"="+cx16,+cx8,+fxsr,+mmx,+popcnt,+sse,+sse2,+sse3,+sse4.1,+sse4.2,+ssse3,+x87" "tune-cpu"="generic" uwtable willreturn writeonly
define void @xamarin_app_init (void (i32, i32, i32, i8**)* %fn) local_unnamed_addr #0
{
	store void (i32, i32, i32, i8**)* %fn, void (i32, i32, i32, i8**)** @get_function_pointer, align 8
	ret void
}

; Names of classes in which marshal methods reside
@mm_class_names = local_unnamed_addr constant [0 x i8*] zeroinitializer, align 8
@__MarshalMethodName_name.0 = internal constant [1 x i8] c"\00", align 1

; mm_method_names
@mm_method_names = local_unnamed_addr constant [1 x %struct.MarshalMethodName] [
	; 0
	%struct.MarshalMethodName {
		i64 0, ; id 0x0; name: 
		i8* getelementptr inbounds ([1 x i8], [1 x i8]* @__MarshalMethodName_name.0, i32 0, i32 0); name
	}
], align 16; end of 'mm_method_names' array


attributes #0 = { "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" uwtable willreturn writeonly "frame-pointer"="none" "target-cpu"="x86-64" "target-features"="+cx16,+cx8,+fxsr,+mmx,+popcnt,+sse,+sse2,+sse3,+sse4.1,+sse4.2,+ssse3,+x87" "tune-cpu"="generic" }
attributes #1 = { "min-legal-vector-width"="0" mustprogress "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" uwtable "frame-pointer"="none" "target-cpu"="x86-64" "target-features"="+cx16,+cx8,+fxsr,+mmx,+popcnt,+sse,+sse2,+sse3,+sse4.1,+sse4.2,+ssse3,+x87" "tune-cpu"="generic" }
attributes #2 = { nounwind }

!llvm.module.flags = !{!0, !1}
!llvm.ident = !{!2}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!2 = !{!"Xamarin.Android remotes/origin/d17-5 @ 45b0e144f73b2c8747d8b5ec8cbd3b55beca67f0"}
!llvm.linker.options = !{}
