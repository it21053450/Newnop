import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import {
  Box, Button, TextField, Typography, Paper, Alert,
  InputAdornment, IconButton, CircularProgress,
} from '@mui/material';
import PersonOutlineIcon from '@mui/icons-material/PersonOutline';
import EmailOutlinedIcon from '@mui/icons-material/EmailOutlined';
import LockOutlinedIcon from '@mui/icons-material/LockOutlined';
import Visibility from '@mui/icons-material/Visibility';
import VisibilityOff from '@mui/icons-material/VisibilityOff';
import DashboardCustomizeRoundedIcon from '@mui/icons-material/DashboardCustomizeRounded';
import { motion } from 'framer-motion';

export default function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();
  const [name, setName]         = useState('');
  const [email, setEmail]       = useState('');
  const [password, setPassword] = useState('');
  const [showPw, setShowPw]     = useState(false);
  const [error, setError]       = useState('');
  const [loading, setLoading]   = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    if (password.length < 6) { setError('Password must be at least 6 characters.'); return; }
    setLoading(true);
    try {
      await register(name, email, password);
      navigate('/');
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setError(msg ?? 'Registration failed. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box sx={{
      minHeight: '100vh',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      background: 'linear-gradient(135deg, #1e1b4b 0%, #3730a3 40%, #5b6ef5 100%)',
      px: 2,
    }}>
      <Box sx={{ position: 'fixed', top: -120, right: -120, width: 400, height: 400,
        borderRadius: '50%', background: 'rgba(129,140,248,0.18)', filter: 'blur(60px)', pointerEvents: 'none' }} />
      <Box sx={{ position: 'fixed', bottom: -100, left: -100, width: 350, height: 350,
        borderRadius: '50%', background: 'rgba(14,165,233,0.15)', filter: 'blur(50px)', pointerEvents: 'none' }} />

      <motion.div
        initial={{ opacity: 0, y: 32 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.5, ease: 'easeOut' }}
        style={{ width: '100%', maxWidth: 420 }}
      >
        <Paper elevation={0} sx={{
          p: { xs: 3, sm: 5 },
          borderRadius: 4,
          background: 'rgba(255,255,255,0.97)',
          boxShadow: '0 24px 80px rgba(15,23,42,0.25)',
        }}>
          <Box sx={{ textAlign: 'center', mb: 4 }}>
            <Box sx={{ display: 'inline-flex', alignItems: 'center', justifyContent: 'center',
              width: 56, height: 56, borderRadius: 3,
              background: 'linear-gradient(135deg, #5b6ef5, #818cf8)', mb: 2,
              boxShadow: '0 8px 24px rgba(91,110,245,0.35)' }}>
              <DashboardCustomizeRoundedIcon sx={{ color: '#fff', fontSize: 30 }} />
            </Box>
            <Typography variant="h4" sx={{ fontFamily: "'Plus Jakarta Sans', sans-serif", fontWeight: 800, color: '#0f172a', mb: 0.5 }}>
              FlowDesk
            </Typography>
            <Typography variant="body2" sx={{ color: '#64748b' }}>
              Create your free account
            </Typography>
          </Box>

          {error && (
            <motion.div initial={{ opacity: 0, y: -8 }} animate={{ opacity: 1, y: 0 }}>
              <Alert severity="error" sx={{ mb: 2.5, borderRadius: 2 }}>{error}</Alert>
            </motion.div>
          )}

          <Box component="form" onSubmit={handleSubmit} sx={{ display: 'flex', flexDirection: 'column', gap: 2.5 }}>
            <TextField
              label="Full name"
              value={name}
              onChange={e => setName(e.target.value)}
              required
              autoFocus
              fullWidth
              InputProps={{
                startAdornment: <InputAdornment position="start"><PersonOutlineIcon sx={{ color: '#94a3b8' }} /></InputAdornment>,
              }}
            />
            <TextField
              label="Email address"
              type="email"
              value={email}
              onChange={e => setEmail(e.target.value)}
              required
              fullWidth
              InputProps={{
                startAdornment: <InputAdornment position="start"><EmailOutlinedIcon sx={{ color: '#94a3b8' }} /></InputAdornment>,
              }}
            />
            <TextField
              label="Password"
              type={showPw ? 'text' : 'password'}
              value={password}
              onChange={e => setPassword(e.target.value)}
              required
              fullWidth
              helperText="Minimum 6 characters"
              InputProps={{
                startAdornment: <InputAdornment position="start"><LockOutlinedIcon sx={{ color: '#94a3b8' }} /></InputAdornment>,
                endAdornment: (
                  <InputAdornment position="end">
                    <IconButton size="small" onClick={() => setShowPw(v => !v)} edge="end">
                      {showPw ? <VisibilityOff fontSize="small" /> : <Visibility fontSize="small" />}
                    </IconButton>
                  </InputAdornment>
                ),
              }}
            />

            <Button
              type="submit"
              variant="contained"
              size="large"
              disabled={loading}
              fullWidth
              sx={{ mt: 0.5, py: 1.4, fontSize: 15, fontWeight: 700,
                background: 'linear-gradient(135deg, #5b6ef5 0%, #818cf8 100%)',
                '&:hover': { background: 'linear-gradient(135deg, #4f46e5 0%, #6366f1 100%)' } }}
            >
              {loading ? <CircularProgress size={22} sx={{ color: '#fff' }} /> : 'Create Account'}
            </Button>
          </Box>

          <Typography variant="body2" sx={{ textAlign: 'center', mt: 3, color: '#64748b' }}>
            Already have an account?{' '}
            <Link to="/login" style={{ color: '#5b6ef5', fontWeight: 600, textDecoration: 'none' }}>
              Sign in →
            </Link>
          </Typography>
        </Paper>
      </motion.div>
    </Box>
  );
}
