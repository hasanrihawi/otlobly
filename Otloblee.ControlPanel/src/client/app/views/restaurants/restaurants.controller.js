(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantsController', restaurantsController);

    restaurantsController.$inject = ['$filter', 'common', '$stateParams', 'ngTableParams', 'restaurantsService', 'askDialog', 'ngDialog'];

    function restaurantsController($filter, common, $stateParams, ngTableParams, restaurantsService, askDialog, ngDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.item = {};
        var data;
        vm.changeStatus = changeStatus;
        vm.addNewRestaurant = addNewRestaurant;
    
        function addNewRestaurant() {
            ngDialog.open({
                template: 'app/views/restaurants/addNewRestaurant/addNewRestaurant.html',
                controller: 'addNewRestaurantController',
                controllerAs: 'vm',
                className: 'ngdialog-theme-default'
            });
        }
        activate();

        function activate() {
            restaurantsService.getAll().then(function (result) {
                data = result;
                vm.tableSorting = new ngTableParams({
                    page: 1,            // show first page
                    count: 10,           // count per page
                    sorting: {
                        name: 'asc'     // initial sorting
                    }
                }, {
                    total: data.length, // length of data
                    getData: function ($defer, params) {
                        // use build-in angular filter
                        var orderedData = params.sorting() ? $filter('orderBy')(data, params.orderBy()) : data;
                        $defer.resolve(orderedData.slice((params.page() - 1) * params.count(), params.page() * params.count()));
                    }
                })

            });
        }


        function changeStatus(userid, status) {
            askDialog.confirm(
                "Are you sure you want to change status of this user", "warning", "Are you sure?", "Ok", "ok, it's changed", function () { console.log("done"); }
                );
        }

   
 

      


    }
})();
