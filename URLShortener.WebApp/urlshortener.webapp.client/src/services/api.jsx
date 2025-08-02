import axios from 'axios';

// Configure axios to use your API Gateway
const API_BASE_URL = 'https://localhost:7000'; // Your API Gateway URL

const api = axios.create({
    baseURL: API_BASE_URL,
    headers: {
        'Content-Type': 'application/json',
    },
});

// Request interceptor
api.interceptors.request.use(
    (config) => {
        console.log('Making request to:', config.url);
        return config;
    },
    (error) => {
        return Promise.reject(error);
    }
);

// Response interceptor
api.interceptors.response.use(
    (response) => {
        return response;
    },
    (error) => {
        console.error('API Error:', error.response?.data || error.message);
        return Promise.reject(error);
    }
);

// API Functions
export const apiService = {
    // Health checks
    getHealth: () => api.get('/api/health'),
    getServicesHealth: () => api.get('/api/health/services'),

    // Redis test endpoints
    testRedisConnection: () => api.get('/api/redistest/connection'),
    testCacheService: () => api.get('/api/redistest/cache-service'),
    testRedisPerformance: () => api.get('/api/redistest/performance'),

    // User endpoints (via gateway)
    getUsers: () => api.get('/api/users'),
    getUser: (id) => api.get(`/api/users/${id}`),
    createUser: (user) => api.post('/api/users', user),

    // URL endpoints (via gateway) - These will be implemented when you create the URL service
    createShortUrl: (request) => api.post('/api/urls', request),
    getUrl: (shortCode) => api.get(`/api/urls/${shortCode}`),
    getUserUrls: (userId) => api.get(`/api/urls/user/${userId}`),

    // Redirect endpoint
    redirect: (shortCode) => api.get(`/${shortCode}`),
};

export default api;