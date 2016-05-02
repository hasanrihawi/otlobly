(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantUsers', restaurantUsers);

    restaurantUsers.$inject = ['common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog', 'ngDialog'];

    function restaurantUsers(common, $stateParams, growlService, restaurantsService, askDialog, ngDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.addNewUser = addNewUser;
        activate();

        function activate() {
        }
        function addNewUser() {
            modalInstances();

        }
        function modalInstances() {
            ngDialog.open({
                template: 'app/views/restaurants/restaurantProfile/users/dialogs/addUserToResturant.html',
                controller: 'addUserToResturant',
                controllerAs:'vm',
                className: 'ngdialog-theme-default'
            });
        }
    }
})();
