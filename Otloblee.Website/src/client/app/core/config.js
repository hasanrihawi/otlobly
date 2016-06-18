(function () {
    'use strict';

    var core = angular.module('app.core');

    core.config(toastrConfig);

    toastrConfig.$inject = ['toastr'];
    /* @ngInject */
    function toastrConfig(toastr) {
        toastr.options.timeOut = 4000;
        toastr.options.positionClass = 'toast-bottom-right';
    }

    var config = {
        appErrorPrefix: '[app Error] ',
        appTitle: 'Otloblee',
        basePath: 'http://localhost/OtlobliApi/'

    };

    core.value('config', config);

    core.config(configure);

    configure.$inject = ['$logProvider', 'routerHelperProvider', 'exceptionHandlerProvider'];
    /* @ngInject */
    function configure($logProvider, routerHelperProvider, exceptionHandlerProvider) {

        if ($logProvider.debugEnabled) {
            $logProvider.debugEnabled(true);
        }

        exceptionHandlerProvider.configure(config.appErrorPrefix);
        routerHelperProvider.configure({ docTitle: + ': ' });
    }

    var translations = {
        Header: {
            Home: 'الصفحة الرئيسية',
            Restaurants: 'المطاعم',
            AboutUs: 'عن اطلبلي',
            Login: 'تسجيل الدخول',
            MyProfile: 'حسابي',
            Logout:'تسجيل خروج'
        },
        MainPage: {
            OrderTakeawayorDeliveryFood: 'الاختيار عليك والطلب علينــا',
            SearchNotes: 'فقط اضغط على تحديد الموقع حتى نقوم بالبحث عن اقرب المطاعم اليك',
            Restaurant: 'مطعم',
            PeopleServed: 'اشخاص قامت بالطلب',
            RegisteredUsers: 'عدد مستخدمين الموقع',
            HowItWorks: 'كيف يتم الطلب',
            HowItWorksComment: 'احصل على الطعام الشهي إلى باب بيتك بـ 4 خطوات بسيطة',
            SearchByAddress: 'البحث عن المطاعم القريبة',
            SearchByAddressComment: 'سنعرض لك جميع المطاعم في منطقتك',
            ChooseARestaurant: 'اختيار مطعم',
            ChooseARestaurantComment: 'لدينا اكثر من 1000 مطعم اونلاين',
            RegisterAndKnowYou: 'تحديد عنوانك وطريقة الدفع',
            RegisterAndKnowYouComment: 'عرفنا عن نفسك بطريقة سهلة وسريعة جداً',
            Delivery: 'طلبك في طريقه اليك',
            DeliveryComment: 'طلبك قادم بسرعة اليك',
            TheMinutesThatUsuallyTakes: 'عدد الدقائق الافتراضية لتصل وجبتك اليك',
            ChooseFromMostPopular: 'المطاعم الاكثر تقييماً',
            ChooseFromMostPopularComment: 'المطاعم الاكثر شعبية حسب تقيماتكم',
            ChooseFromOverRestaurants: 'ابحث عن طلبك بين 1000 مطعم لدينا',
            ChooseFromOverRestaurantsComment: 'نبحث عن جميع المطاعم المحيطة بك والقريبة منك في اي مكان كنت',
            ViewAllRestaurants: 'عرض المطاعم',
            SearchButton: 'عرض المطاعم القريبة'

        },
        Restaurnts: {
            WeFoundThisAmountOfRestaurants: 'عدد المطاعم القريبة',
            WeFoundThisAmountOfRestaurantsComment: 'لقد اوجدنا المطاعم المحيطة بمنطقتك وبحسب التصنيف الموجود',
        },
        UserManagement: {
            WelcomeToNewUser: 'فريق موقع اطلبلي يرحب بك معنا',
            YouCanRegisterWithUsFree: 'يمكنك الحصول على جميع خدمات اطلبلي مجاناً, فقط قم بالسجيل معنا',
            AddNewUser: 'اضافة مستخدم جديد',
            UserName: 'اسم المستخدم',
            FirstName: 'الاسم الاول',
            Surname: 'الكنية',
            Mobile: 'رقم الجوال',
            Email: 'البريد الالكتروني',
            Address: 'عنوانك',
            Password: 'كلمة المرور',
            ConfirmPassword: 'تأكيد كلمة المرور',
            Code: 'الرمز',
            ResendCode: 'اعادة ارسال الرمز',
            MobileActivationPage : 'تفعيل هاتفك الجوال',
            LoginPage: 'تسجيل الدخول الى الموقع'
        }



    };

    core.config(['$translateProvider', function ($translateProvider) {
        // add translation table
        $translateProvider
            .translations('ar', translations)
            .preferredLanguage('ar');
    }]);

    core.config(['cfpLoadingBarProvider', function(cfpLoadingBarProvider) {
    cfpLoadingBarProvider.spinnerTemplate = '<div id="preloader"><div class="sk-spinner sk-spinner-wave" id="status"><div class="sk-rect1"></div><div class="sk-rect2"></div><div class="sk-rect3"></div><div class="sk-rect4"></div><div class="sk-rect5"></div></div></div>';
  }])

})();
