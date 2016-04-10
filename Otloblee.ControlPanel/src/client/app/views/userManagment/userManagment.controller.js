(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('userManagmentController', userManagmentController);

    userManagmentController.$inject = ['$filter', 'common', '$stateParams', 'ngTableParams', 'userManagmentService', 'askDialog'];

    function userManagmentController($filter, common, $stateParams, ngTableParams, userManagmentService,askDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.item = {};
        var data;
        vm.changeStatus = changeStatus;
        activate();

        function changeStatus(userid, status) {
            askDialog.confirm(
                "Are you sure you want to change status of this user", "warning", "Are you sure?", "Ok", "ok, it's changed", function () { console.log("done"); }
                );
        }

        //Sorting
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

        function activate() {
                data = userManagmentService.getAllUsers();
        }

       
    }
})();
