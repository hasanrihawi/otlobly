
(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('loginController', loginController);

    loginController.$inject = ['common', '$location', 'auth', 'loginService', '$state'];

    function loginController(common, $location, auth, loginService,$state) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.title = 'login';
        vm.content = [];
        vm.cridential = {};
        vm.getlogin = getlogin;
        vm.customValidation = false;
        vm.submitted = false;
        vm.submit = submit;

        vm.registerUser = registerUser;
        this.login = 1;
        this.register = 0;
        this.forgot = 0;

        activate();
        //////////////////////////
        function activate() {
        }


        function registerUser(user) {
            $state.go('loginApp.confirm');

            //loginService.register(user)
            //                .then(loginSuccess, loginField);
            //                function loginSuccess(userInfo) {
            //                    $state.go('loginApp.confirm');
            //                 }
            //                 function loginField() {
            //                     logger.error("please try register again")
            //                 }

        }
        function getlogin(login) {
            var loginData = { userName: login.userName, password: login.password };
            return auth.login(loginData)
                .then(loginSuccess, loginField);

            function loginSuccess(userInfo) {
                $location.path('/');
            }
            function loginField() {
                vm.customValidation = true;
            }
        }

        function submit(login) {
            console.log(login);
            // Set the 'submitted' flag to true
            vm.submitted = true;
            return getlogin(login);
        }

    }
})();
