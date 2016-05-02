(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('addUserToResturant', addUserToResturant);

    addUserToResturant.$inject = ['common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog', 'ngDialog','userManagmentService'];

    function addUserToResturant(common, $stateParams, growlService, restaurantsService, askDialog, ngDialog,userManagmentService) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.submit = submit;
        activate();
        vm.restaurantRoles = userManagmentService.getResturantRoles();
        function activate() {
            console.log(vm.restaurantRoles);

        }
        function submit(dialogInfo) {
            console.log(dialogInfo);
        }

     
    }
})();
