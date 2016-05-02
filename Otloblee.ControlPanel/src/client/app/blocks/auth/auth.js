(function () {
    'use strict';

    angular
        .module('blocks.auth')
        .factory('auth', auth);

    auth.$inject = ['$http', '$cookieStore', 'exception', '$filter'];

    function auth($http, $cookieStore, exception, $filter) {

        var accessLevels = routingConfig.accessLevels,
            userRoles = routingConfig.userRoles,
            currentUser = $cookieStore.get('user') || { id: '', username: '', email: '', token: '', firstName: '', lastName: '', expired: '', role: userRoles.public };
        console.log(getRole('user'));
        //$cookieStore.remove('user');

        var service = {
            authorize: authorize,
            isLoggedIn: isLoggedIn,
            register: register,
            login: login,
            logout: logout,
            accessLevels: accessLevels,
            userRoles: userRoles,
            resetUser:resetUser,
            user: currentUser
        };

        return service;
        ///////////////
        function getRole(roleName) {
            return userRoles[roleName]
        }
        function changeUser(userInfo) {
            var _user = { firstName: userInfo.firstName,lastName:userInfo.lastName,expired: userInfo.expires_in, token: userInfo.access_token, role: getRole(userInfo.Roles) };
            $cookieStore.put('user', _user);
            angular.extend(currentUser, _user);
        }

        function authorize(accessLevel, role) {
            if (role === undefined) {
                role = currentUser.role;
            }
            return accessLevel.bitMask & role.bitMask;
        }

        function isLoggedIn(user) {
            if (user === undefined) {
                user = currentUser;
            }
            return user.role.title === userRoles.user.title || user.role.title === userRoles.user.title;
        }

        function register(user, success, error) {
            $http.post('/register', user).success(function (res) {
                changeUser(res);
                success();
            }).error(error);
        }

        function login(loginData) {
            var data = 'grant_type=password&username=' + loginData.userName + '&password=' + loginData.password;
            resetUser();

            return $http.post('api/oauth/token',
                data,
                {
                    headers: {'Content-Type': 'application/x-www-form-urlencoded'}
                })
                .then(function (userInfo) {
                    console.log(userInfo);
                    changeUser(userInfo.data);
                    return userInfo.data;
                })
                .catch(function (error) {
                    //console.log('error : ', error);
                    //return exception.catcher(error.data.error_description)(error);
                });
        }

        function logout() {
            resetUser();
            //return $http.post('api/account/signout')
            //    .then(function () {
            //        resetUser();
            //    }).catch(function (error) {
            //        return exception.catcher('Error in signning out!')(error);
            //    });
        }

        function resetUser() {
            $cookieStore.remove('user');
            angular.extend(currentUser, {
                id: '', username: '', email: '', token: '', role: userRoles.public
            });
        }
    }
})();