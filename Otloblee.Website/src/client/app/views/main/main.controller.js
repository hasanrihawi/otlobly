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


        function activate() {

        }

        function getLocation() {
            $geolocation.getCurrentPosition({
                timeout: 60000
            }).then(function (position) {
                restaurantsService.getAll(true).then(function () {
                    $state.go("restaurants", { gpslng: position.coords.longitude , gpslat:  position.coords.latitude });
                });
            });
        }
    }
})();
