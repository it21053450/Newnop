import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getProjects, createProject, deleteProject } from '../api/projects';
import type { Project } from '../types';
import Navbar from '../components/Navbar';
import {
  Box, Button, TextField, Typography, Card, CardContent, CardActions,
  Chip, Alert, CircularProgress, Dialog, DialogTitle, DialogContent,
  DialogActions, IconButton, Tooltip, Skeleton,
} from '@mui/material';
import AddRoundedIcon from '@mui/icons-material/AddRounded';
import FolderRoundedIcon from '@mui/icons-material/FolderRounded';
import DeleteOutlineRoundedIcon from '@mui/icons-material/DeleteOutlineRounded';
import ArrowForwardRoundedIcon from '@mui/icons-material/ArrowForwardRounded';
import GroupsRoundedIcon from '@mui/icons-material/GroupsRounded';
import TaskAltRoundedIcon from '@mui/icons-material/TaskAltRounded';
import { motion, AnimatePresence } from 'framer-motion';

const CARD_COLORS = [
  'linear-gradient(135deg,#6366f1,#818cf8)',
  'linear-gradient(135deg,#0ea5e9,#38bdf8)',
  'linear-gradient(135deg,#8b5cf6,#a78bfa)',
  'linear-gradient(135deg,#10b981,#34d399)',
  'linear-gradient(135deg,#f59e0b,#fbbf24)',
  'linear-gradient(135deg,#ef4444,#f87171)',
];

export default function ProjectsPage() {
  const { user } = useAuth();
  const [projects, setProjects]   = useState<Project[]>([]);
  const [loading, setLoading]     = useState(true);
  const [showForm, setShowForm]   = useState(false);
  const [newName, setNewName]     = useState('');
  const [newDesc, setNewDesc]     = useState('');
  const [error, setError]         = useState('');
  const [creating, setCreating]   = useState(false);

  const fetchProjects = async () => {
    setLoading(true);
    try {
      const { data } = await getProjects();
      setProjects(data.data ?? []);
    } catch {
      setError('Failed to load projects.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchProjects(); }, []);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newName.trim()) return;
    setCreating(true);
    try {
      await createProject(newName.trim(), newDesc.trim() || undefined);
      setNewName(''); setNewDesc(''); setShowForm(false);
      fetchProjects();
    } catch {
      setError('Failed to create project.');
    } finally {
      setCreating(false);
    }
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Delete this project and all its tasks?')) return;
    try {
      await deleteProject(id);
      setProjects(p => p.filter(x => x.id !== id));
    } catch {
      setError('Failed to delete project.');
    }
  };

  void user;

  return (
    <Box sx={{ minHeight: '100vh', background: '#f0f4fa' }}>
      <Navbar />

      <Box sx={{ maxWidth: 1200, mx: 'auto', px: { xs: 2, sm: 3 }, py: 4 }}>

        {/* Header */}
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 4 }}>
          <Box>
            <Typography variant="h4" sx={{
              fontFamily: "'Plus Jakarta Sans', sans-serif", fontWeight: 800,
              color: '#0f172a', letterSpacing: '-0.02em',
            }}>
              My Projects
            </Typography>
            <Typography variant="body2" sx={{ color: '#64748b', mt: 0.5 }}>
              {projects.length} project{projects.length !== 1 ? 's' : ''} in your workspace
            </Typography>
          </Box>
          <Button
            variant="contained"
            startIcon={<AddRoundedIcon />}
            onClick={() => setShowForm(true)}
            sx={{ borderRadius: 3, py: 1.2, px: 3, fontWeight: 700 }}
          >
            New Project
          </Button>
        </Box>

        {error && <Alert severity="error" sx={{ mb: 3, borderRadius: 2 }} onClose={() => setError('')}>{error}</Alert>}

        {/* Loading skeletons */}
        {loading && (
          <Box sx={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: 3 }}>
            {[1, 2, 3].map(i => (
              <Skeleton key={i} variant="rectangular" height={200} sx={{ borderRadius: 3 }} />
            ))}
          </Box>
        )}

        {/* Empty state */}
        {!loading && projects.length === 0 && (
          <Box sx={{ textAlign: 'center', py: 10 }}>
            <FolderRoundedIcon sx={{ fontSize: 64, color: '#cbd5e1', mb: 2 }} />
            <Typography variant="h6" sx={{ color: '#64748b', mb: 1 }}>No projects yet</Typography>
            <Typography variant="body2" sx={{ color: '#94a3b8', mb: 3 }}>Create your first project to get started</Typography>
            <Button variant="contained" startIcon={<AddRoundedIcon />} onClick={() => setShowForm(true)}>
              Create Project
            </Button>
          </Box>
        )}

        {/* Project grid */}
        {!loading && projects.length > 0 && (
          <Box sx={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: 3 }}>
            <AnimatePresence>
              {projects.map((p, i) => (
                <motion.div
                  key={p.id}
                  initial={{ opacity: 0, y: 20 }}
                  animate={{ opacity: 1, y: 0 }}
                  exit={{ opacity: 0, scale: 0.95 }}
                  transition={{ duration: 0.3, delay: i * 0.06 }}
                  whileHover={{ y: -4, transition: { duration: 0.2 } }}
                >
                  <Card sx={{ borderRadius: 3, overflow: 'visible', height: '100%',
                    display: 'flex', flexDirection: 'column',
                    boxShadow: '0 4px 20px rgba(15,23,42,0.08)',
                    '&:hover': { boxShadow: '0 12px 40px rgba(15,23,42,0.14)' },
                    transition: 'box-shadow 0.25s ease',
                  }}>
                    {/* Colored top bar */}
                    <Box sx={{
                      height: 8, borderRadius: '12px 12px 0 0',
                      background: CARD_COLORS[i % CARD_COLORS.length],
                    }} />

                    <CardContent sx={{ p: 3, flexGrow: 1 }}>
                      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', mb: 1.5 }}>
                        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.2 }}>
                          <Box sx={{ width: 36, height: 36, borderRadius: 2,
                            background: CARD_COLORS[i % CARD_COLORS.length],
                            display: 'flex', alignItems: 'center', justifyContent: 'center',
                            boxShadow: '0 4px 12px rgba(0,0,0,0.15)', flexShrink: 0 }}>
                            <FolderRoundedIcon sx={{ color: '#fff', fontSize: 18 }} />
                          </Box>
                          <Typography
                            component={Link}
                            to={`/projects/${p.id}`}
                            sx={{ fontWeight: 700, fontSize: '1.05rem', color: '#0f172a',
                              textDecoration: 'none', '&:hover': { color: '#5b6ef5' },
                              transition: 'color 0.2s', lineHeight: 1.3 }}
                          >
                            {p.name}
                          </Typography>
                        </Box>
                        <Chip
                          icon={<TaskAltRoundedIcon />}
                          label={`${p.taskCount}`}
                          size="small"
                          sx={{ background: '#eef2ff', color: '#5b6ef5', fontWeight: 700,
                            '& .MuiChip-icon': { color: '#5b6ef5', fontSize: 14 } }}
                        />
                      </Box>

                      <Typography variant="body2" sx={{ color: '#64748b', mb: 2, minHeight: 40, lineHeight: 1.6 }}>
                        {p.description || 'No description'}
                      </Typography>

                      <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.6 }}>
                        <GroupsRoundedIcon sx={{ fontSize: 15, color: '#94a3b8' }} />
                        <Typography variant="caption" sx={{ color: '#94a3b8', fontWeight: 500 }}>
                          {p.members.length} member{p.members.length !== 1 ? 's' : ''} · by {p.ownerName}
                        </Typography>
                      </Box>
                    </CardContent>

                    <CardActions sx={{ px: 3, pb: 2.5, pt: 0, gap: 1 }}>
                      <Button
                        component={Link}
                        to={`/projects/${p.id}`}
                        variant="contained"
                        endIcon={<ArrowForwardRoundedIcon />}
                        size="small"
                        sx={{ flexGrow: 1, borderRadius: 2, fontWeight: 600,
                          background: CARD_COLORS[i % CARD_COLORS.length] }}
                      >
                        Open
                      </Button>
                      <Tooltip title="Delete project">
                        <IconButton
                          size="small"
                          onClick={() => handleDelete(p.id)}
                          sx={{ color: '#ef4444', border: '1px solid #fecaca',
                            '&:hover': { background: '#fff1f2' }, borderRadius: 2 }}
                        >
                          <DeleteOutlineRoundedIcon fontSize="small" />
                        </IconButton>
                      </Tooltip>
                    </CardActions>
                  </Card>
                </motion.div>
              ))}
            </AnimatePresence>
          </Box>
        )}
      </Box>

      {/* Create project dialog */}
      <Dialog open={showForm} onClose={() => setShowForm(false)} maxWidth="sm" fullWidth
        PaperProps={{ sx: { borderRadius: 3 } }}>
        <DialogTitle sx={{ fontFamily: "'Plus Jakarta Sans', sans-serif", fontWeight: 700 }}>
          New Project
        </DialogTitle>
        <Box component="form" onSubmit={handleCreate}>
          <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2.5, pt: 1 }}>
            <TextField
              label="Project name *"
              value={newName}
              onChange={e => setNewName(e.target.value)}
              required
              autoFocus
              fullWidth
            />
            <TextField
              label="Description (optional)"
              value={newDesc}
              onChange={e => setNewDesc(e.target.value)}
              multiline
              rows={3}
              fullWidth
            />
          </DialogContent>
          <DialogActions sx={{ px: 3, pb: 2.5 }}>
            <Button onClick={() => setShowForm(false)} sx={{ color: '#64748b' }}>Cancel</Button>
            <Button type="submit" variant="contained" disabled={creating || !newName.trim()}>
              {creating ? <CircularProgress size={18} sx={{ color: '#fff' }} /> : 'Create Project'}
            </Button>
          </DialogActions>
        </Box>
      </Dialog>
    </Box>
  );
}
