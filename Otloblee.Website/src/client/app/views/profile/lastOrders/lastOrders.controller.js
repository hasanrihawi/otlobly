(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('lastOrdersController', lastOrdersController);

    lastOrdersController.$inject = ['profileService'];
    function lastOrdersController(profileService) {
        var vm = this;
        vm.items = [];

        activate();

        ////////////////

        function activate() {

            getLastOrders();
        }

        function getLastOrders() {
            profileService.getLastOrders().then(function (result) {
                for(var i=0;i>result.length;i++){}
                vm.items = result;
            });

        }
    }
})();