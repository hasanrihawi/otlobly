(function() {
'use strict';

    angular
        .module('app.views')
        .controller('checkOutController', checkOutController);

    checkOutController.$inject = ['restaurantsService'];
    function checkOutController(restaurantsService) {
        var vm = this;
              vm.bill = restaurantsService.bill.get();

        activate();

        ////////////////

        function activate() {


            console.log(vm.bill);
         }
    }
})();