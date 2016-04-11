
(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('loginController', loginController);

    loginController.$inject = ['common', '$location', 'auth'];

    function loginController(common, $location, auth) {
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


        this.login = 1;
        this.register = 0;
        this.forgot = 0;

        activate();
        //////////////////////////
        function activate() {
        }
        function getlogin(login) {
            var loginData = { userName: login.userName, password: login.password };
            return auth.login(loginData)
                .then(loginSuccess, loginField);

            function loginSuccess(userInfo) {
                $location.path('/journey/start');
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
