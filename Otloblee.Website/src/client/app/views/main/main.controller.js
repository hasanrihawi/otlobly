(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('mainPageController', mainPageController);

    mainPageController.$inject = ['$timeout', '$state', '$scope', 'growlService', '$geolocation', 'restaurantsService'];
    /* @ngInject */
    function mainPageController($timeout, $state, $scope, growlService, $geolocation, restaurantsService) {
        var vm = this;
        vm.getLocation = getLocation;
        activate();
        vm.map2 = { center: { latitude: 45, longitude: -73 }, zoom: 8 };


        function activate() {

        }

        function getLocation() {
             restaurantsService.general.foodTypes().then(function(results) {
            vm.foodTypes= results;
            });
            $geolocation.getCurrentPosition({
                timeout: 60000
            }).then(function (position) {
                restaurantsService.getAll(true).then(function () {
                    restaurantsService.setLocation(position.coords.longitude, position.coords.latitude);
                    $state.go("restaurants", { gpslng: position.coords.longitude , gpslat:  position.coords.latitude });
                });
            });
        }
    }
})();
