import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { TicketStatus } from "../types/ticket";
import type { UpdateTicketRequest } from "../types/ticket";
import { useAppDispatch, useAppSelector } from "../redux/store";
import { fetchTicketById, editTicket } from "../redux/ticketSlice";
import { useAuth } from "../context/AuthContext";
import toast from "react-hot-toast";
import {
  Container,
  Card,
  CardContent,
  Typography,
  Button,
  Grid,
  Box,
  Chip,
  TextField,
  MenuItem,
  Select,
  FormControl,
  InputLabel,
  Divider,
  CircularProgress,
  Paper,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import SmartToyIcon from "@mui/icons-material/SmartToy";

const statusColors: Record<string, "info" | "warning" | "success" | "default"> = {
  New: "info",
  InProgress: "warning",
  Resolved: "success",
  Closed: "default",
};

export default function TicketDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { isAdmin } = useAuth();
  const { currentTicket: ticket, loading } = useAppSelector((state) => state.tickets);

  const [status, setStatus] = useState<TicketStatus>(TicketStatus.New);
  const [resolution, setResolution] = useState("");
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (id) dispatch(fetchTicketById(id));
  }, [id, dispatch]);

  useEffect(() => {
    if (ticket) {
      setStatus(ticket.status);
      setResolution(ticket.resolution ?? "");
    }
  }, [ticket]);

  const handleSave = async () => {
    if (!id || !ticket) return;
    setSaving(true);
    try {
      const request: UpdateTicketRequest = {};
      if (status !== ticket.status) request.status = status;
      if (resolution !== (ticket.resolution ?? "")) request.resolution = resolution;

      await dispatch(editTicket({ id, request })).unwrap();
      toast.success("Ticket updated successfully!");
    } catch {
      toast.error("Failed to update ticket.");
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", py: 8 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (!ticket) {
    return (
      <Container maxWidth="md" sx={{ py: 4 }}>
        <Typography>Ticket not found.</Typography>
      </Container>
    );
  }

  return (
    <Container maxWidth="md" sx={{ py: 3 }}>
      <Button
        startIcon={<ArrowBackIcon />}
        onClick={() => navigate("/")}
        sx={{ mb: 2 }}
      >
        Back to Tickets
      </Button>

      <Card elevation={2}>
        <CardContent sx={{ p: 3 }}>
          <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 3 }}>
            <Typography variant="h5" fontWeight={700}>
              Ticket Details
            </Typography>
            <Chip
              label={ticket.status}
              color={statusColors[ticket.status] ?? "default"}
              variant="filled"
            />
          </Box>

          <Divider sx={{ mb: 3 }} />

          <Grid container spacing={2} sx={{ mb: 3 }}>
            <Grid size={{ xs: 12, sm: 6 }}>
              <Typography variant="caption" color="text.secondary" fontWeight={600} textTransform="uppercase">
                Ticket ID
              </Typography>
              <Typography variant="body2" fontFamily="monospace">{ticket.id}</Typography>
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <Typography variant="caption" color="text.secondary" fontWeight={600} textTransform="uppercase">
                Customer Name
              </Typography>
              <Typography variant="body2">{ticket.fullName}</Typography>
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <Typography variant="caption" color="text.secondary" fontWeight={600} textTransform="uppercase">
                Email
              </Typography>
              <Typography variant="body2">{ticket.email}</Typography>
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <Typography variant="caption" color="text.secondary" fontWeight={600} textTransform="uppercase">
                Created
              </Typography>
              <Typography variant="body2">{new Date(ticket.createdAt).toLocaleString()}</Typography>
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <Typography variant="caption" color="text.secondary" fontWeight={600} textTransform="uppercase">
                Last Updated
              </Typography>
              <Typography variant="body2">{new Date(ticket.updatedAt).toLocaleString()}</Typography>
            </Grid>
          </Grid>

          <Box sx={{ mb: 3 }}>
            <Typography variant="caption" color="text.secondary" fontWeight={600} textTransform="uppercase">
              Description
            </Typography>
            <Paper variant="outlined" sx={{ p: 2, mt: 0.5, bgcolor: "grey.50" }}>
              <Typography variant="body2" sx={{ whiteSpace: "pre-wrap", wordBreak: "break-word", overflowWrap: "break-word" }}>
                {ticket.description}
              </Typography>
            </Paper>
          </Box>

          {ticket.summary && (
            <Box sx={{ mb: 3 }}>
              <Typography variant="caption" color="text.secondary" fontWeight={600} textTransform="uppercase">
                <SmartToyIcon sx={{ fontSize: 14, mr: 0.5, verticalAlign: "middle" }} />
                AI Summary
              </Typography>
              <Paper variant="outlined" sx={{ p: 2, mt: 0.5, bgcolor: "primary.50", borderColor: "primary.200" }}>
                <Typography variant="body2" fontStyle="italic" color="primary.dark">
                  {ticket.summary}
                </Typography>
              </Paper>
            </Box>
          )}

          {ticket.imagePath && (
            <Box sx={{ mb: 3 }}>
              <Typography variant="caption" color="text.secondary" fontWeight={600} textTransform="uppercase">
                Attached Image
              </Typography>
              <Box sx={{ mt: 0.5 }}>
                <img
                  src={`http://localhost:5212${ticket.imagePath}`}
                  alt="Ticket attachment"
                  style={{ maxWidth: "100%", maxHeight: 300, borderRadius: 8, border: "1px solid #e0e0e0" }}
                />
              </Box>
            </Box>
          )}

          <Divider sx={{ my: 3 }} />

          {isAdmin ? (
            <Box>
              <Typography variant="h6" fontWeight={600} gutterBottom>
                Update Ticket
              </Typography>
              <FormControl fullWidth margin="normal" size="small">
                <InputLabel>Status</InputLabel>
                <Select
                  value={status}
                  label="Status"
                  onChange={(e) => setStatus(e.target.value as TicketStatus)}
                >
                  {Object.values(TicketStatus).map((s) => (
                    <MenuItem key={s} value={s}>{s}</MenuItem>
                  ))}
                </Select>
              </FormControl>
              <TextField
                label="Resolution"
                value={resolution}
                onChange={(e) => setResolution(e.target.value)}
                multiline
                rows={4}
                fullWidth
                margin="normal"
                size="small"
                placeholder="Add resolution notes..."
              />
              <Button
                variant="contained"
                onClick={handleSave}
                disabled={saving}
                sx={{ mt: 1 }}
              >
                {saving ? <CircularProgress size={20} /> : "Save Changes"}
              </Button>
            </Box>
          ) : (
            <Typography variant="body2" color="text.secondary" fontStyle="italic" textAlign="center" py={2}>
              Login as admin to edit this ticket.
            </Typography>
          )}
        </CardContent>
      </Card>
    </Container>
  );
}
