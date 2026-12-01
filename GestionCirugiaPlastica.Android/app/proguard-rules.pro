# Keep Retrofit/Gson DTOs and models intact when minification is enabled
-keep class com.tangerclinic.gestioncirugiaplastica.data.dto.** { *; }
-keep class com.tangerclinic.gestioncirugiaplastica.data.model.** { *; }
-keepattributes Signature
-keepattributes *Annotation*

# OkHttp & Retrofit
-dontwarn okhttp3.**
-dontwarn retrofit2.**
