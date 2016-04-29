(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantProfileController', restaurantProfileController);

    restaurantProfileController.$inject = ['$state','$filter', 'common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog'];

    function restaurantProfileController($state,$filter, common, $stateParams, growlService, restaurantsService, askDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.emailAddress = "malinda.h@gmail.com";
        vm.twitter = "@malinda";
        vm.twitterUrl = "twitter.com/malinda";
        vm.skype = "malinda.hollaway";
        vm.addressSuite = "44-46 Morningside Road";
        vm.addressCity = "Edinburgh";
        vm.addressCountry = "Scotland";
        activate();

        function activate() {
            getRestaurantInfo($stateParams.resturantId);
        }

        function getRestaurantInfo(resturantId) {
            restaurantsService.resturantInfo.getById($stateParams.resturantId).then(function (result) {
                if (!result) {
                    //$state.go();
                }
                vm.restaurantInfo = result;
                console.log(vm.restaurantInfo);
                $state.go('restaurants.profile.information');

            });


        }

    }
})();
