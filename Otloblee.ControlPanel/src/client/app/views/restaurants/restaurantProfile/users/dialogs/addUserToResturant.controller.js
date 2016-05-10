(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('addUserToResturant', addUserToResturant);

    addUserToResturant.$inject = ['$scope','common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog', 'ngDialog','userManagmentService'];

    function addUserToResturant($scope,common, $stateParams, growlService, restaurantsService, askDialog, ngDialog, userManagmentService) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.submit = submit;
        activate();
        vm.restaurantRoles = userManagmentService.getResturantRoles();
        function activate() {

        }
        function submit(dialogInfo) {
            console.log(dialogInfo);
            restaurantsService.users.add($scope.ngDialogData.resturantId, dialogInfo.email, dialogInfo.role).then(function (result) {
                alert('done');

            });
        }

     
    }
})();
