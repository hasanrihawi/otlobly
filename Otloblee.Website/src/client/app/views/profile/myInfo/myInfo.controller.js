(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('myInfoController', myInfoController);

    myInfoController.$inject = ['profileService'];
    function myInfoController(profileService) {
        var vm = this;
        vm.editData = false;
        vm.submit = submit;
        activate();
        vm.user = null;
        ////////////////

        function activate() {
            profileService.getMyInfo().then(function (result) {
                vm.user = result;
            });
        }

        function submit(user) {
            profileService.updateMyInfo(user).then(function (result) {
                vm.editData = false;
            });

        }
    }
})();