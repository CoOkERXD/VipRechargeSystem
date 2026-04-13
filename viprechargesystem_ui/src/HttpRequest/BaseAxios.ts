import router from "@/router";
import axios from "axios";

axios.defaults.baseURL = 'https://localhost:7066/api/'

axios.interceptors.request.use(config => {
    if (localStorage['token'] != null) {
        if (config?.headers != null) {
            config.headers.Authorization = "Bearer " + localStorage['token'];
            // console.log(config.headers.Authorization);
        }
    }
    return config;
},
    error => {
        return Promise.reject(error);
    })

axios.interceptors.response.use(response => {
    return response.data
},
    error => {
        try {
            switch (error.response.status) {
                case 401:
                    router.push('/login')
                    break;

                default:
                    break;
            }
        }
        catch {
            // alert("登录已过期");
        }
        finally {
            return Promise.reject(error);
        }
    })

export default axios