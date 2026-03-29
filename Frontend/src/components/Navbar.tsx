import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import {
  AppBar, Toolbar, Typography, Button, Box, Chip, Avatar,
} from '@mui/material';
import DashboardCustomizeRoundedIcon from '@mui/icons-material/DashboardCustomizeRounded';
import LogoutRoundedIcon from '@mui/icons-material/LogoutRounded';
import AdminPanelSettingsRoundedIcon from '@mui/icons-material/AdminPanelSettingsRounded';

export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => { logout(); navigate('/login'); };

  const initials = user?.name
    ? user.name.split(' ').map(w => w[0]).slice(0, 2).join('').toUpperCase()
    : '?';

  return (
    <AppBar position="sticky" elevation={0} sx={{
      background: 'linear-gradient(135deg, #1e1b4b 0%, #3730a3 60%, #4f46e5 100%)',
      borderBottom: '1px solid rgba(255,255,255,0.08)',
    }}>
      <Toolbar sx={{ px: { xs: 2, sm: 3 }, minHeight: 64 }}>
        {/* Brand */}
        <Box component={Link} to="/" sx={{
          display: 'flex', alignItems: 'center', gap: 1.2,
          textDecoration: 'none', flexGrow: 1,
        }}>
          <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'center',
            width: 36, height: 36, borderRadius: 2,
            background: 'rgba(255,255,255,0.15)', backdropFilter: 'blur(8px)' }}>
            <DashboardCustomizeRoundedIcon sx={{ color: '#fff', fontSize: 20 }} />
          </Box>
          <Typography sx={{
            fontFamily: "'Plus Jakarta Sans', sans-serif",
            fontWeight: 800, fontSize: '1.25rem', color: '#fff', letterSpacing: '-0.02em',
          }}>
            FlowDesk
          </Typography>
        </Box>

        {user && (
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
            {user.role === 'Admin' && (
              <Chip
                icon={<AdminPanelSettingsRoundedIcon />}
                label="Admin"
                size="small"
                sx={{ background: 'rgba(245,158,11,0.2)', color: '#fcd34d',
                  border: '1px solid rgba(245,158,11,0.35)', fontWeight: 700,
                  '& .MuiChip-icon': { color: '#fcd34d' } }}
              />
            )}
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1,
              background: 'rgba(255,255,255,0.1)', borderRadius: 3,
              px: 1.5, py: 0.5 }}>
              <Avatar sx={{ width: 28, height: 28, fontSize: 12, fontWeight: 700,
                background: 'linear-gradient(135deg, #818cf8, #a5b4fc)' }}>
                {initials}
              </Avatar>
              <Typography sx={{ color: 'rgba(255,255,255,0.9)', fontSize: 13, fontWeight: 500 }}>
                {user.name}
              </Typography>
            </Box>
            <Button
              onClick={handleLogout}
              size="small"
              startIcon={<LogoutRoundedIcon />}
              sx={{ color: 'rgba(255,255,255,0.75)', fontWeight: 600, fontSize: 13,
                border: '1px solid rgba(255,255,255,0.2)', borderRadius: 2,
                px: 1.5, py: 0.5,
                '&:hover': { background: 'rgba(255,255,255,0.12)', color: '#fff',
                  borderColor: 'rgba(255,255,255,0.4)' } }}
            >
              Sign out
            </Button>
          </Box>
        )}
      </Toolbar>
    </AppBar>
  );
}
