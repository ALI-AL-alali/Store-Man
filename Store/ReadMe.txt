لازم تكتب هي التعمليات اول ما تشغل المشروع مشان تحمل البكجات الللازمة 

Install-Package Microsoft.EntityFrameworkCore -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.0


من فوق بالناف بتختار 
tools 
بعدها بتختار 
NuGet....
وبتكتب التعمليات ضمنها مشان يتحملو 

=======================================
بعدين بتجي بتكتب هي التعليمتين كمان ضمن ال 
NuGet...

هدول هنن بالترتيب 

dotnet ef migrations add Init1 --project Store
dotnet ef database update --project Store

=======================================