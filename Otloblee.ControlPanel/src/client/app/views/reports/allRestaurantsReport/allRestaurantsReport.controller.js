(function() {
'use strict';

    angular
        .module('app.views')
        .controller('allRestaurantsReportController', allRestaurantsReportController);

    allRestaurantsReportController.$inject = [];
    function allRestaurantsReportController() {
          var vm = this;
        vm.orders = null;

        activate();

        ////////////////

        function activate() {

            getRestaurants();
        }

        function getRestaurants(){

      
        }
    }
})();