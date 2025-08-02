import React, { useState } from 'react';
import { Link2, Copy, ExternalLink, Zap } from 'lucide-react';
import { apiService } from '../services/api';

export const HomePage = () => {
    const [url, setUrl] = useState('');
    const [customCode, setCustomCode] = useState('');
    const [shortUrl, setShortUrl] = useState(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState('');
    const [copied, setCopied] = useState(false);

    const handleSubmit = async (e) => {
        e.preventDefault();
        if (!url) return;

        setLoading(true);
        setError('');
        setShortUrl(null);

        try {
            // Validate URL
            new URL(url);

            const request = {
                originalUrl: url,
                customCode: customCode || undefined,
            };

            const response = await apiService.createShortUrl(request);
            setShortUrl(response.data);
            setUrl('');
            setCustomCode('');
        } catch (err) {
            if (err.name === 'TypeError') {
                setError('Please enter a valid URL (include http:// or https://)');
            } else {
                setError(err.response?.data?.message || 'Failed to create short URL');
            }
        } finally {
            setLoading(false);
        }
    };

    const copyToClipboard = async () => {
        if (shortUrl) {
            await navigator.clipboard.writeText(shortUrl.shortUrl);
            setCopied(true);
            setTimeout(() => setCopied(false), 2000);
        }
    };

    const openUrl = () => {
        if (shortUrl) {
            window.open(shortUrl.shortUrl, '_blank');
        }
    };

    return (
        <div className="max-w-4xl mx-auto">
            {/* Hero Section */}
            <div className="text-center mb-12">
                <div className="flex justify-center mb-6">
                    <div className="bg-blue-100 p-4 rounded-full">
                        <Link2 className="w-12 h-12 text-blue-600" />
                    </div>
                </div>
                <h1 className="text-4xl font-bold text-gray-900 mb-4">
                    URL Shortener
                </h1>
                <p className="text-xl text-gray-600 mb-8">
                    Transform long URLs into short, manageable links with advanced analytics
                </p>
            </div>

            {/* URL Shortener Form */}
            <div className="bg-white rounded-xl shadow-lg p-8 mb-8">
                <form onSubmit={handleSubmit} className="space-y-6">
                    <div>
                        <label htmlFor="url" className="block text-sm font-medium text-gray-700 mb-2">
                            Enter URL to shorten
                        </label>
                        <input
                            type="url"
                            id="url"
                            value={url}
                            onChange={(e) => setUrl(e.target.value)}
                            placeholder="https://example.com/very-long-url-that-needs-shortening"
                            className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                            required
                        />
                    </div>

                    <div>
                        <label htmlFor="customCode" className="block text-sm font-medium text-gray-700 mb-2">
                            Custom short code (optional)
                        </label>
                        <div className="flex">
                            <span className="inline-flex items-center px-3 rounded-l-lg border border-r-0 border-gray-300 bg-gray-50 text-gray-500 text-sm">
                                localhost:7000/
                            </span>
                            <input
                                type="text"
                                id="customCode"
                                value={customCode}
                                onChange={(e) => setCustomCode(e.target.value.replace(/[^a-zA-Z0-9-_]/g, ''))}
                                placeholder="my-custom-link"
                                className="flex-1 px-4 py-3 border border-gray-300 rounded-r-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                                maxLength={20}
                            />
                        </div>
                        <p className="text-sm text-gray-500 mt-1">
                            Leave empty for auto-generated code
                        </p>
                    </div>

                    {error && (
                        <div className="bg-red-50 border border-red-200 rounded-lg p-4">
                            <p className="text-red-700 text-sm">{error}</p>
                        </div>
                    )}

                    <button
                        type="submit"
                        disabled={loading || !url}
                        className="w-full bg-blue-600 hover:bg-blue-700 disabled:bg-gray-400 text-white font-semibold py-3 px-6 rounded-lg transition duration-200 flex items-center justify-center space-x-2"
                    >
                        {loading ? (
                            <>
                                <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
                                <span>Shortening...</span>
                            </>
                        ) : (
                            <>
                                <Zap className="w-5 h-5" />
                                <span>Shorten URL</span>
                            </>
                        )}
                    </button>
                </form>
            </div>

            {/* Result Section */}
            {shortUrl && (
                <div className="bg-green-50 border border-green-200 rounded-xl p-8">
                    <h3 className="text-lg font-semibold text-green-800 mb-4">
                        🎉 Your short URL is ready!
                    </h3>

                    <div className="bg-white rounded-lg p-4 mb-4">
                        <div className="flex items-center justify-between">
                            <div className="flex-1 mr-4">
                                <p className="text-sm text-gray-600 mb-1">Short URL:</p>
                                <p className="text-lg font-mono text-blue-600 break-all">
                                    {shortUrl.shortUrl}
                                </p>
                            </div>
                            <div className="flex space-x-2">
                                <button
                                    onClick={copyToClipboard}
                                    className="flex items-center space-x-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg transition duration-200"
                                >
                                    <Copy className="w-4 h-4" />
                                    <span>{copied ? 'Copied!' : 'Copy'}</span>
                                </button>
                                <button
                                    onClick={openUrl}
                                    className="flex items-center space-x-2 bg-gray-600 hover:bg-gray-700 text-white px-4 py-2 rounded-lg transition duration-200"
                                >
                                    <ExternalLink className="w-4 h-4" />
                                    <span>Visit</span>
                                </button>
                            </div>
                        </div>
                    </div>

                    <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-sm">
                        <div>
                            <p className="text-gray-600">Original URL:</p>
                            <p className="font-medium truncate" title={shortUrl.originalUrl}>
                                {shortUrl.originalUrl}
                            </p>
                        </div>
                        <div>
                            <p className="text-gray-600">Short Code:</p>
                            <p className="font-medium">{shortUrl.shortCode}</p>
                        </div>
                        <div>
                            <p className="text-gray-600">Clicks:</p>
                            <p className="font-medium">{shortUrl.clickCount}</p>
                        </div>
                        <div>
                            <p className="text-gray-600">Created:</p>
                            <p className="font-medium">
                                {new Date(shortUrl.createdAt).toLocaleDateString()}
                            </p>
                        </div>
                    </div>
                </div>
            )}

            {/* Features Section */}
            <div className="grid md:grid-cols-3 gap-8 mt-12">
                <div className="text-center">
                    <div className="bg-purple-100 w-16 h-16 rounded-full flex items-center justify-center mx-auto mb-4">
                        <Zap className="w-8 h-8 text-purple-600" />
                    </div>
                    <h3 className="text-xl font-semibold mb-2">Fast & Reliable</h3>
                    <p className="text-gray-600">
                        Powered by Redis caching for lightning-fast redirects
                    </p>
                </div>

                <div className="text-center">
                    <div className="bg-green-100 w-16 h-16 rounded-full flex items-center justify-center mx-auto mb-4">
                        <Link2 className="w-8 h-8 text-green-600" />
                    </div>
                    <h3 className="text-xl font-semibold mb-2">Custom Links</h3>
                    <p className="text-gray-600">
                        Create memorable custom short codes for your brand
                    </p>
                </div>

                <div className="text-center">
                    <div className="bg-blue-100 w-16 h-16 rounded-full flex items-center justify-center mx-auto mb-4">
                        <ExternalLink className="w-8 h-8 text-blue-600" />
                    </div>
                    <h3 className="text-xl font-semibold mb-2">Analytics Ready</h3>
                    <p className="text-gray-600">
                        Track clicks and analyze your link performance
                    </p>
                </div>
            </div>
        </div>
    );
};