import React, { useEffect, useState } from 'react';
import MetricsDisplay from './components/MetricsDisplay';
import { fetchMetrics } from './services/api';

function App() {
    const [metrics, setMetrics] = useState({ cpu: 0, ram: 0 });

    useEffect(() => {
        const interval = setInterval(() => {
            fetchMetrics().then(data => {
                setMetrics(data);
            });
        }, 5000); // Fetch metrics every 5 seconds

        return () => clearInterval(interval);
    }, []);

    return (
        <div className="App">
            <h1>Real-Time CPU and RAM Usage</h1>
            <MetricsDisplay cpu={metrics.cpu} ram={metrics.ram} />
        </div>
    );
}

export default App;