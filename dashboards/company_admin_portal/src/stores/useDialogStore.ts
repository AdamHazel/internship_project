import { create } from 'zustand';

/*
 * Zustand store for managing dialog states across the application
 * Allows saving form state when switching between dialogs
 */

export interface LocationFormData {
  name: string;
  address: string;
  city: string;
  zipCode: string;
  country: string;
  selectedAdminIds: string[];
}

interface DialogStore {
  // Location dialog state
  isLocationDialogOpen: boolean;
  locationFormData: LocationFormData | null;
  newlyCreatedAdminId: string | null; // Track newly created admin to auto-select
  
  // Location Admin dialog state
  isLocationAdminDialogOpen: boolean;
  
  // Actions
  openLocationDialog: (data?: LocationFormData) => void;
  closeLocationDialog: () => void;
  saveLocationFormData: (data: LocationFormData) => void;
  clearLocationFormData: () => void;
  
  openLocationAdminDialog: () => void;
  closeLocationAdminDialog: () => void;
  
  // When creating LocationAdmin from Location dialog
  openLocationAdminFromLocation: (locationData: LocationFormData) => void;
  returnToLocationDialog: (newAdminId?: string) => void;
}

export const useDialogStore = create<DialogStore>((set) => ({
  // Initial state
  isLocationDialogOpen: false,
  locationFormData: null,
  newlyCreatedAdminId: null,
  isLocationAdminDialogOpen: false,
  
  // Location dialog actions
  openLocationDialog: (data) => set({ 
    isLocationDialogOpen: true,
    locationFormData: data || null,
  }),
  
  closeLocationDialog: () => set({ 
    isLocationDialogOpen: false,
  }),
  
  saveLocationFormData: (data) => set({ 
    locationFormData: data,
  }),
  
  clearLocationFormData: () => set({ 
    locationFormData: null,
    newlyCreatedAdminId: null,
  }),
  
  // Location Admin dialog actions
  openLocationAdminDialog: () => set({ 
    isLocationAdminDialogOpen: true,
  }),
  
  closeLocationAdminDialog: () => set({ 
    isLocationAdminDialogOpen: false,
  }),
  
  // Flow: Location -> LocationAdmin -> Location
  openLocationAdminFromLocation: (locationData) => set({
    isLocationDialogOpen: false,
    locationFormData: locationData,
    isLocationAdminDialogOpen: true,
  }),
  
  returnToLocationDialog: (newAdminId) => set({
    isLocationAdminDialogOpen: false,
    isLocationDialogOpen: true,
    newlyCreatedAdminId: newAdminId || null,
    // locationFormData is preserved
  }),
}));
