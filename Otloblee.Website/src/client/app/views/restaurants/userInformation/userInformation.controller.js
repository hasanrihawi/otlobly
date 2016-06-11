(function() {
'use strict';

    angular
        .module('app.views')
        .controller('userInformationController', userInformationController);

    userInformationController.$inject = ['restaurantsService'];
    function userInformationController(restaurantsService) {
        var vm = this;

      vm.bill = restaurantsService.bill.get();


        activate();

        ////////////////

        function activate() {


         }

           
    }
})();