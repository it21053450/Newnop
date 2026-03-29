import { useEffect, useState, useCallback } from 'react';
import { useParams, Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getProject, addMember, removeMember } from '../api/projects';
import { getTasks, updateTaskStatus, archiveTask, deleteTask } from '../api/tasks';
import { getUsers } from '../api/users';
import type { Project, Task, User } from '../types';
import Navbar from '../components/Navbar';
import TaskCard from '../components/TaskCard';
import CreateTaskModal from '../components/CreateTaskModal';
import EditTaskModal from '../components/EditTaskModal';
import {
  Box, Button, Typography, Chip, Alert, CircularProgress,
  Select, MenuItem, FormControl, InputLabel, Avatar,
} from '@mui/material';
import AddRoundedIcon from '@mui/icons-material/AddRounded';
import GroupsRoundedIcon from '@mui/icons-material/GroupsRounded';
import Inventory2OutlinedIcon from '@mui/icons-material/Inventory2Outlined';
import ArrowBackRoundedIcon from '@mui/icons-material/ArrowBackRounded';
import PersonAddRoundedIcon from '@mui/icons-material/PersonAddRounded';
import CloseRoundedIcon from '@mui/icons-material/CloseRounded';
import { motion, AnimatePresence } from 'framer-motion';

// ── Kanban column definitions ─────────────────────────────────────────────────
const COLUMNS = [
  { status: 0, label: 'To Do',       color: '#6366f1', bg: '#eef2ff', border: '#c7d2fe' },
  { status: 1, label: 'In Progress', color: '#d97706', bg: '#fffbeb', border: '#fde68a' },
  { status: 2, label: 'Done',        color: '#16a34a', bg: '#f0fdf4', border: '#bbf7d0' },
];

export default function ProjectDetailPage() {
  const { id }   = useParams<{ id: string }>();
  const { user } = useAuth();

  const [project, setProject]         = useState<Project | null>(null);
  const [tasks, setTasks]             = useState<Task[]>([]);
  const [allUsers, setAllUsers]       = useState<User[]>([]);
  const [loading, setLoading]         = useState(true);
  const [error, setError]             = useState('');

  const [showCreate, setShowCreate]   = useState(false);
  const [editTask, setEditTask]       = useState<Task | null>(null);

  const [showMgmt, setShowMgmt]       = useState(false);
  const [addUserId, setAddUserId]     = useState('');
  const [memberError, setMemberError] = useState('');

  const [showArchived, setShowArchived] = useState(false);

  const fetchAll = useCallback(async () => {
    if (!id) return;
    setLoading(true);
    try {
      const [projRes, tasksRes, usersRes] = await Promise.all([
        getProject(id),
        getTasks(id, { pageSize: 200, isArchived: showArchived ? true : undefined }),
        getUsers(),
      ]);
      setProject(projRes.data.data ?? null);
      setTasks(tasksRes.data.data?.items ?? []);
      setAllUsers(usersRes.data.data ?? []);
    } catch {
      setError('Failed to load project.');
    } finally {
      setLoading(false);
    }
  }, [id, showArchived]);

  useEffect(() => { fetchAll(); }, [fetchAll]);

  const handleStatusChange = async (taskId: string, status: number) => {
    if (!id) return;
    try {
      const { data } = await updateTaskStatus(id, taskId, status);
      if (data.data) setTasks(prev => prev.map(t => t.id === taskId ? data.data! : t));
    } catch { setError('Failed to update status.'); }
  };

  const handleArchive = async (taskId: string) => {
    if (!id) return;
    try {
      await archiveTask(id, taskId);
      setTasks(prev => prev.map(t => t.id === taskId ? { ...t, isArchived: true } : t));
    } catch { setError('Failed to archive task.'); }
  };

  const handleDelete = async (taskId: string) => {
    if (!id || !confirm('Delete this task?')) return;
    try {
      await deleteTask(id, taskId);
      setTasks(prev => prev.filter(t => t.id !== taskId));
    } catch { setError('Failed to delete task.'); }
  };

  const handleTaskCreated = (task: Task) => {
    setTasks(prev => [task, ...prev]);
    setShowCreate(false);
  };

  const handleTaskEdited = (updated: Task) => {
    setTasks(prev => prev.map(t => t.id === updated.id ? updated : t));
    setEditTask(null);
  };

  const handleAddMember = async () => {
    if (!id || !addUserId) return;
    setMemberError('');
    try {
      await addMember(id, addUserId);
      setAddUserId('');
      fetchAll();
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setMemberError(msg ?? 'Failed to add member.');
    }
  };

  const handleRemoveMember = async (userId: string) => {
    if (!id) return;
    try { await removeMember(id, userId); fetchAll(); }
    catch { setError('Failed to remove member.'); }
  };

  const grouped    = (status: number) => tasks.filter(t => t.status === status && !t.isArchived);
  const archived   = tasks.filter(t => t.isArchived);
  const nonMembers = allUsers.filter(u => !project?.members.some(m => m.userId === u.id));

  if (loading) return (
    <Box sx={{ minHeight: '100vh', background: '#f0f4fa' }}>
      <Navbar />
      <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: 300 }}>
        <CircularProgress />
      </Box>
    </Box>
  );

  if (!project) return (
    <Box sx={{ minHeight: '100vh', background: '#f0f4fa' }}>
      <Navbar />
      <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: 300 }}>
        <Typography color="error">{error || 'Project not found.'}</Typography>
      </Box>
    </Box>
  );

  return (
    <Box sx={{ minHeight: '100vh', background: '#f0f4fa' }}>
      <Navbar />

      <Box sx={{ maxWidth: 1400, mx: 'auto', px: { xs: 2, sm: 3 }, py: 3 }}>

        {/* ── Header ───────────────────────────────────────────────────────── */}
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start',
          flexWrap: 'wrap', gap: 2, mb: 3 }}>
          <Box>
            <Box component={Link} to="/" sx={{ display: 'inline-flex', alignItems: 'center', gap: 0.5,
              color: '#64748b', fontSize: 13, textDecoration: 'none', mb: 1,
              '&:hover': { color: '#5b6ef5' } }}>
              <ArrowBackRoundedIcon sx={{ fontSize: 16 }} /> All Projects
            </Box>
            <Typography variant="h4" sx={{ fontFamily: "'Plus Jakarta Sans', sans-serif",
              fontWeight: 800, color: '#0f172a', letterSpacing: '-0.02em', mb: 0.3 }}>
              {project.name}
            </Typography>
            {project.description && (
              <Typography variant="body2" sx={{ color: '#64748b', mb: 0.5 }}>{project.description}</Typography>
            )}
            <Typography variant="caption" sx={{ color: '#94a3b8' }}>
              {tasks.length} task{tasks.length !== 1 ? 's' : ''} · Owner: {project.ownerName}
            </Typography>
          </Box>

          <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap' }}>
            <Button variant="contained" startIcon={<AddRoundedIcon />}
              onClick={() => setShowCreate(true)}
              sx={{ borderRadius: 2.5, fontWeight: 700 }}>
              New Task
            </Button>
            <Button variant="outlined" startIcon={<GroupsRoundedIcon />}
              onClick={() => setShowMgmt(v => !v)}
              sx={{ borderRadius: 2.5, fontWeight: 600, borderColor: '#cbd5e1', color: '#475569',
                background: '#fff', '&:hover': { borderColor: '#5b6ef5', color: '#5b6ef5', background: '#eef2ff' } }}>
              Members ({project.members.length})
            </Button>
            <Button variant="outlined" startIcon={<Inventory2OutlinedIcon />}
              onClick={() => setShowArchived(v => !v)}
              sx={{ borderRadius: 2.5, fontWeight: 600, borderColor: '#cbd5e1', color: '#475569',
                background: showArchived ? '#fffbeb' : '#fff',
                '&:hover': { borderColor: '#d97706', color: '#d97706', background: '#fffbeb' } }}>
              {showArchived ? 'Hide Archived' : `Archived (${archived.length})`}
            </Button>
          </Box>
        </Box>

        {error && <Alert severity="error" sx={{ mb: 2, borderRadius: 2 }} onClose={() => setError('')}>{error}</Alert>}

        {/* ── Member panel ─────────────────────────────────────────────────── */}
        <AnimatePresence>
          {showMgmt && (
            <motion.div initial={{ opacity: 0, y: -12 }} animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: -12 }} transition={{ duration: 0.25 }}>
              <Box sx={{ background: '#fff', border: '1px solid #e2e8f0', borderRadius: 3, p: 3, mb: 3 }}>
                <Typography variant="h6" sx={{ fontWeight: 700, mb: 2 }}>Team Members</Typography>
                <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1, mb: 2.5 }}>
                  {project.members.map(m => {
                    const initials = m.name.split(' ').map((w: string) => w[0]).slice(0, 2).join('').toUpperCase();
                    return (
                      <Chip
                        key={m.userId}
                        avatar={<Avatar sx={{ background: 'linear-gradient(135deg,#5b6ef5,#818cf8)', fontSize: 11, fontWeight: 700 }}>{initials}</Avatar>}
                        label={m.name}
                        onDelete={user?.email !== m.email ? () => handleRemoveMember(m.userId) : undefined}
                        deleteIcon={<CloseRoundedIcon />}
                        sx={{ background: '#eef2ff', color: '#3730a3', fontWeight: 600,
                          '& .MuiChip-deleteIcon': { color: '#6366f1', '&:hover': { color: '#4f46e5' } } }}
                      />
                    );
                  })}
                </Box>
                <Box sx={{ display: 'flex', gap: 1.5, alignItems: 'center', flexWrap: 'wrap' }}>
                  <FormControl size="small" sx={{ minWidth: 260 }}>
                    <InputLabel>Add member</InputLabel>
                    <Select value={addUserId} label="Add member"
                      onChange={e => setAddUserId(e.target.value)}
                      sx={{ borderRadius: 2 }}>
                      <MenuItem value=""><em>Select a user</em></MenuItem>
                      {nonMembers.map(u => (
                        <MenuItem key={u.id} value={u.id}>{u.name} ({u.email})</MenuItem>
                      ))}
                    </Select>
                  </FormControl>
                  <Button variant="contained" startIcon={<PersonAddRoundedIcon />}
                    onClick={handleAddMember} disabled={!addUserId}
                    sx={{ borderRadius: 2, fontWeight: 600 }}>
                    Add
                  </Button>
                </Box>
                {memberError && <Alert severity="error" sx={{ mt: 1.5, borderRadius: 2 }}>{memberError}</Alert>}
              </Box>
            </motion.div>
          )}
        </AnimatePresence>

        {/* ── Kanban Board ─────────────────────────────────────────────────── */}
        <Box sx={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 2.5, alignItems: 'start' }}>
          {COLUMNS.map(col => {
            const colTasks = grouped(col.status);
            return (
              <Box key={col.status} sx={{
                background: '#f8fafc',
                borderRadius: 3,
                border: '1px solid',
                borderColor: col.border,
                overflow: 'hidden',
              }}>
                {/* Column header */}
                <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center',
                  px: 2, py: 1.5, background: '#fff',
                  borderBottom: '3px solid', borderColor: col.color }}>
                  <Typography sx={{ fontWeight: 800, fontSize: 13, color: col.color, letterSpacing: '0.05em', textTransform: 'uppercase' }}>
                    {col.label}
                  </Typography>
                  <Chip label={colTasks.length} size="small"
                    sx={{ background: col.bg, color: col.color, fontWeight: 700, height: 22, fontSize: 12 }} />
                </Box>

                {/* Tasks */}
                <Box sx={{ display: 'flex', flexDirection: 'column', gap: 1.5, p: 1.5, minHeight: 140 }}>
                  <AnimatePresence>
                    {colTasks.length === 0 ? (
                      <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'center',
                        height: 80, color: '#cbd5e1', fontSize: 13 }}>
                        No tasks
                      </Box>
                    ) : colTasks.map(t => (
                      <TaskCard key={t.id} task={t}
                        onStatusChange={handleStatusChange}
                        onArchive={handleArchive}
                        onDelete={handleDelete}
                        onEdit={setEditTask}
                      />
                    ))}
                  </AnimatePresence>
                </Box>
              </Box>
            );
          })}
        </Box>

        {/* ── Archived section ─────────────────────────────────────────────── */}
        <AnimatePresence>
          {showArchived && archived.length > 0 && (
            <motion.div initial={{ opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: 16 }} transition={{ duration: 0.3 }}>
              <Box sx={{ mt: 4, background: '#fffbeb', border: '1px solid #fde68a',
                borderRadius: 3, p: 3 }}>
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 1, mb: 2 }}>
                  <Inventory2OutlinedIcon sx={{ color: '#d97706' }} />
                  <Typography variant="h6" sx={{ fontWeight: 700, color: '#92400e' }}>
                    Archived Tasks ({archived.length})
                  </Typography>
                </Box>
                <Box sx={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: 1.5 }}>
                  {archived.map(t => (
                    <TaskCard key={t.id} task={t}
                      onStatusChange={handleStatusChange}
                      onArchive={handleArchive}
                      onDelete={handleDelete}
                      onEdit={setEditTask}
                    />
                  ))}
                </Box>
              </Box>
            </motion.div>
          )}
        </AnimatePresence>
      </Box>

      {/* ── Modals ───────────────────────────────────────────────────────────── */}
      {showCreate && (
        <CreateTaskModal projectId={id!} members={project.members}
          onCreated={handleTaskCreated} onClose={() => setShowCreate(false)} />
      )}
      {editTask && (
        <EditTaskModal task={editTask} members={project.members}
          onUpdated={handleTaskEdited} onClose={() => setEditTask(null)} />
      )}
    </Box>
  );
}
