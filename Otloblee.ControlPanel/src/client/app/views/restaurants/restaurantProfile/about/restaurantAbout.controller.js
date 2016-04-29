(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantAbout', restaurantAbout);

    restaurantAbout.$inject = ['$filter', 'common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog', '$geolocation'];

    function restaurantAbout($filter, common, $stateParams, growlService, restaurantsService, askDialog, $geolocation) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.restaurantInfo = {};
        //User
        vm.profileSummary = "Sed eu est vulputate, fringilla ligula ac, maximus arcu. Donec sed felis vel magna mattis ornare ut non turpis. Sed id arcu elit. Sed nec sagittis tortor. Mauris ante urna, ornare sit amet mollis eu, aliquet ac ligula. Nullam dolor metus, suscipit ac imperdiet nec, consectetur sed ex. Sed cursus porttitor leo.";

        vm.emailAddress = "malinda.h@gmail.com";
        vm.twitter = "@malinda";
        vm.twitterUrl = "twitter.com/malinda";
        vm.skype = "malinda.hollaway";
        vm.addressSuite = "44-46 Morningside Road";
        vm.addressCity = "Edinburgh";
        vm.addressCountry = "Scotland";
        vm.edit = {};
        //Edit
        vm.editSummary = 0;
        vm.editInfo = 0;
        vm.editContact = 0;
        vm.editRules = 0;
        vm.showEdit = function (section) {
            if (section === 'editInfo') {
                vm.edit = angular.copy(vm.restaurantInfo);
                
                vm.editInfo = 1;
            }
            if (section === 'editRules') {
                vm.edit = angular.copy(vm.restaurantInfo);
                vm.editRules = 1;
            }
            if (section === 'editContact') {
                vm.edit = angular.copy(vm.restaurantInfo);
                vm.editContact = 1;
            }
        }
        vm.submit = function (item, message, edit) {
            console.log(edit);
            vm.restaurantInfo = angular.copy(vm.edit);
            vm.edit = {};
              if (item === 'profileInfo') {
                vm.editInfo = 0;
                restaurantsService.resturantInfo.setRestaurantInfo({
                    id: vm.restaurantInfo.id,
                    nameEnglish:  vm.restaurantInfo.nameEnglish,
                    nameArabic:  vm.restaurantInfo.nameArabic,
                    country:  vm.restaurantInfo.country,
                    restaurantType:  vm.restaurantInfo.restaurantType,
                    foodType:  vm.restaurantInfo.foodType,
                    descriptionArabic:  vm.restaurantInfo.descriptionArabic,
                    descriptionEnglish:  vm.restaurantInfo.descriptionEnglish,
                    fullAddressEnglish:  vm.restaurantInfo.fullAddressEnglish,
                    fullAddressArabic:  vm.restaurantInfo.fullAddressArabic
                });

            }

            if (item === 'profileContact') {
                vm.editContact = 0;
                restaurantsService.resturantInfo.setRestaurantInfo({
                    id: vm.restaurantInfo.id,
                    phoneNumber1: vm.restaurantInfo.phoneNumber1,
                    phoneNumber2: vm.restaurantInfo.phoneNumber2,
                    website: vm.restaurantInfo.website,
                });
            }
            if (item === 'rules') {
                vm.editRules = 0;
                restaurantsService.resturantInfo.setRestaurantInfo({
                    id: vm.restaurantInfo.id,
                    startWorkTime:  vm.restaurantInfo.startWorkTime,
                    endWorkTime:  vm.restaurantInfo.endWorkTime,
                    minAmountForFreeDelivery:  vm.restaurantInfo.minAmountForFreeDelivery,
                    deliveryFees:  vm.restaurantInfo.deliveryFees,
                    currency:  vm.restaurantInfo.currency,
                });
            }

            growlService.growl('تم التعديل بنجاح', 'inverse');
        }

        activate();

        function activate() {
            restaurantsService.resturantInfo.getById($stateParams.resturantId).then(function (result) {
                console.log(result);
                vm.restaurantInfo = result;

            });
        }

    }
})();
