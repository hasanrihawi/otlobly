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
        basePath: 'http://localhost:3006/'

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
        DashBoard: "القائمة الرئيسية",
        OTLOBLEE: 'اطلبلي',
        Slider: {
            ViewProfile: 'عرض الملف الشخصي',
            Settings: 'الاعدادات',
            Logout: 'تسجيل خروج',
            DashBoard: 'لوحة التحكم',
            WebsiteInformation: 'معلومات الموقع',
            UserManagement: 'ادارة المستخدمين',
            RestaurantsManagement: 'ادارة المطاعم',
            Reports: 'التقارير',
            ViewAllUsers: 'عرض المستخدمين',
            ViewAllRestaurants: 'عرض المطاعم'

        },
        Pages: {
            Admin: {
                Restaurants: {
                    RestaurantMembers: 'المطاعم المشتركة',
                    RestaurantMemberDescripe:'هذه الصفحة تحوي جميع المطاعم المشتركة',
                    Name:'الاسم',
                    Email:'الايميل',
                    CreatedByUser:'انشئ بواسطة',
                    PaymentType:'نوعية الاشتراك',
                    State:'الحالة',
                    IsSuspended:'هل هو متوقف',
                }
            }

        }

    };

    core.config(['$translateProvider', function ($translateProvider) {
        // add translation table
        $translateProvider
          .translations('ar', translations)
          .preferredLanguage('ar');
    }]);

})();
