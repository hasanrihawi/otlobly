(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('addUserController', addUserController);

    addUserController.$inject = ['$filter', 'common', '$stateParams', 'ngTableParams', 'loginService', 'askDialog', '$state', 'growlService'];

    function addUserController($filter, common, $stateParams, ngTableParams, loginService, askDialog, $state, growlService) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.submit = submit; 
  
        activate();

  
        function submit(user) {
                loginService.register(user)
                                .then(function (result) {
                                    if (result) {
                                        growlService.growl('تمت الاضافة بنجاح', 'success');
                                        $state.go('userManagment');
                                    }
                                });
            }

        function activate() {
        
        }

    }
})();
