Imports System

Namespace TimerTL
	Public Enum NtStatus As UInteger
		SuccessOrWait0
		Wait1
		Wait2
		Wait3
		Wait63 = 63UI
		Abandoned = 128UI
		AbandonedWait0 = 128UI
		AbandonedWait1
		AbandonedWait2
		AbandonedWait3
		AbandonedWait63 = 191UI
		UserApc
		KernelApc = 256UI
		Alerted
		Timeout
		Pending
		Reparse
		MoreEntries
		NotAllAssigned
		SomeNotMapped
		OpLockBreakInProgress
		VolumeMounted
		RxActCommitted
		NotifyCleanup
		NotifyEnumDir
		NoQuotasForAccount
		PrimaryTransportConnectFailed
		PageFaultTransition = 272UI
		PageFaultDemandZero
		PageFaultCopyOnWrite
		PageFaultGuardPage
		PageFaultPagingFile
		CrashDump = 278UI
		ReparseObject = 280UI
		NothingToTerminate = 290UI
		ProcessNotInJob
		ProcessInJob
		ProcessCloned = 297UI
		FileLockedWithOnlyReaders
		FileLockedWithWriters
		Informational = 1073741824UI
		ObjectNameExists = 1073741824UI
		ThreadWasSuspended
		WorkingSetLimitRange
		ImageNotAtBase
		RegistryRecovered = 1073741833UI
		Warning = 2147483648UI
		GuardPageViolation
		DatatypeMisalignment
		Breakpoint
		SingleStep
		BufferOverflow
		NoMoreFiles
		HandlesClosed = 2147483658UI
		PartialCopy = 2147483661UI
		DeviceBusy = 2147483665UI
		InvalidEaName = 2147483667UI
		EaListInconsistent
		NoMoreEntries = 2147483674UI
		LongJump = 2147483686UI
		DllMightBeInsecure = 2147483691UI
		[Error] = 3221225472UI
		Unsuccessful
		NotImplemented
		InvalidInfoClass
		InfoLengthMismatch
		AccessViolation
		InPageError
		PagefileQuota
		InvalidHandle
		BadInitialStack
		BadInitialPc
		InvalidCid
		TimerNotCanceled
		InvalidParameter
		NoSuchDevice
		NoSuchFile
		InvalidDeviceRequest
		EndOfFile
		WrongVolume
		NoMediaInDevice
		NoMemory = 3221225495UI
		NotMappedView = 3221225497UI
		UnableToFreeVm
		UnableToDeleteSection
		IllegalInstruction = 3221225501UI
		AlreadyCommitted = 3221225505UI
		AccessDenied
		BufferTooSmall
		ObjectTypeMismatch
		NonContinuableException
		BadStack = 3221225512UI
		NotLocked = 3221225514UI
		NotCommitted = 3221225517UI
		InvalidParameterMix = 3221225520UI
		ObjectNameInvalid = 3221225523UI
		ObjectNameNotFound
		ObjectNameCollision
		ObjectPathInvalid = 3221225529UI
		ObjectPathNotFound
		ObjectPathSyntaxBad
		DataOverrun
		DataLate
		DataError
		CrcError
		SectionTooBig
		PortConnectionRefused
		InvalidPortHandle
		SharingViolation
		QuotaExceeded
		InvalidPageProtection
		MutantNotOwned
		SemaphoreLimitExceeded
		PortAlreadySet
		SectionNotImage
		SuspendCountExceeded
		ThreadIsTerminating
		BadWorkingSetLimit
		IncompatibleFileMap
		SectionProtection
		EasNotSupported
		EaTooLarge
		NonExistentEaEntry
		NoEasOnFile
		EaCorruptError
		FileLockConflict
		LockNotGranted
		DeletePending
		CtlFileNotSupported
		UnknownRevision
		RevisionMismatch
		InvalidOwner
		InvalidPrimaryGroup
		NoImpersonationToken
		CantDisableMandatory
		NoLogonServers
		NoSuchLogonSession
		NoSuchPrivilege
		PrivilegeNotHeld
		InvalidAccountName
		UserExists
		NoSuchUser
		GroupExists
		NoSuchGroup
		MemberInGroup
		MemberNotInGroup
		LastAdmin
		WrongPassword
		IllFormedPassword
		PasswordRestriction
		LogonFailure
		AccountRestriction
		InvalidLogonHours
		InvalidWorkstation
		PasswordExpired
		AccountDisabled
		NoneMapped
		TooManyLuidsRequested
		LuidsExhausted
		InvalidSubAuthority
		InvalidAcl
		InvalidSid
		InvalidSecurityDescr
		ProcedureNotFound
		InvalidImageFormat
		NoToken
		BadInheritanceAcl
		RangeNotLocked
		DiskFull
		ServerDisabled
		ServerNotDisabled
		TooManyGuidsRequested
		GuidsExhausted
		InvalidIdAuthority
		AgentsExhausted
		InvalidVolumeLabel
		SectionNotExtended
		NotMappedData
		ResourceDataNotFound
		ResourceTypeNotFound
		ResourceNameNotFound
		ArrayBoundsExceeded
		FloatDenormalOperand
		FloatDivideByZero
		FloatInexactResult
		FloatInvalidOperation
		FloatOverflow
		FloatStackCheck
		FloatUnderflow
		IntegerDivideByZero
		IntegerOverflow
		PrivilegedInstruction
		TooManyPagingFiles
		FileInvalid
		InstanceNotAvailable = 3221225643UI
		PipeNotAvailable
		InvalidPipeState
		PipeBusy
		IllegalFunction
		PipeDisconnected
		PipeClosing
		PipeConnected
		PipeListening
		InvalidReadMode
		IoTimeout
		FileForcedClosed
		ProfilingNotStarted
		ProfilingNotStopped
		NotSameDevice = 3221225684UI
		FileRenamed
		CantWait = 3221225688UI
		PipeEmpty
		CantTerminateSelf = 3221225691UI
		InternalError = 3221225701UI
		InvalidParameter1 = 3221225711UI
		InvalidParameter2
		InvalidParameter3
		InvalidParameter4
		InvalidParameter5
		InvalidParameter6
		InvalidParameter7
		InvalidParameter8
		InvalidParameter9
		InvalidParameter10
		InvalidParameter11
		InvalidParameter12
		MappedFileSizeZero = 3221225758UI
		TooManyOpenedFiles
		Cancelled
		CannotDelete
		InvalidComputerName
		FileDeleted
		SpecialAccount
		SpecialGroup
		SpecialUser
		MembersPrimaryGroup
		FileClosed
		TooManyThreads
		ThreadNotInProcess
		TokenAlreadyInUse
		PagefileQuotaExceeded
		CommitmentLimit
		InvalidImageLeFormat
		InvalidImageNotMz
		InvalidImageProtect
		InvalidImageWin16
		LogonServer
		DifferenceAtDc
		SynchronizationRequired
		DllNotFound
		IoPrivilegeFailed = 3221225783UI
		OrdinalNotFound
		EntryPointNotFound
		ControlCExit
		PortNotSet = 3221226323UI
		DebuggerInactive
		CallbackBypass = 3221226755UI
		PortClosed = 3221227264UI
		MessageLost
		InvalidMessage
		RequestCanceled
		RecursiveDispatch
		LpcReceiveBufferExpected
		LpcInvalidConnectionUsage
		LpcRequestsNotAllowed
		ResourceInUse
		ProcessIsProtected = 3221227282UI
		VolumeDirty = 3221227526UI
		FileCheckedOut = 3221227777UI
		CheckOutRequired
		BadFileType
		FileTooLarge
		FormsAuthRequired
		VirusInfected
		VirusDeleted
		TransactionalConflict = 3222863873UI
		InvalidTransaction
		TransactionNotActive
		TmInitializationFailed
		RmNotActive
		RmMetadataCorrupt
		TransactionNotJoined
		DirectoryNotRm
		CouldNotResizeLog
		TransactionsUnsupportedRemote
		LogResizeInvalidSize
		RemoteFileVersionMismatch
		CrmProtocolAlreadyExists = 3222863887UI
		TransactionPropagationFailed
		CrmProtocolNotFound
		TransactionSuperiorExists
		TransactionRequestNotValid
		TransactionNotRequested
		TransactionAlreadyAborted
		TransactionAlreadyCommitted
		TransactionInvalidMarshallBuffer
		CurrentTransactionNotValid
		LogGrowthFailed
		ObjectNoLongerExists = 3222863905UI
		StreamMiniversionNotFound
		StreamMiniversionNotValid
		MiniversionInaccessibleFromSpecifiedTransaction
		CantOpenMiniversionWithModifyIntent
		CantCreateMoreStreamMiniversions
		HandleNoLongerValid = 3222863912UI
		NoTxfMetadata
		LogCorruptionDetected = 3222863920UI
		CantRecoverWithHandleOpen
		RmDisconnected
		EnlistmentNotSuperior
		RecoveryNotNeeded
		RmAlreadyStarted
		FileIdentityNotPersistent
		CantBreakTransactionalDependency
		CantCrossRmBoundary
		TxfDirNotEmpty
		IndoubtTransactionsExist
		TmVolatile
		RollbackTimerExpired
		TxfAttributeCorrupt
		EfsNotAllowedInTransaction
		TransactionalOpenNotAllowed
		TransactedMappingUnsupportedRemote
		TxfMetadataAlreadyPresent
		TransactionScopeCallbacksNotSet
		TransactionRequiredPromotion
		CannotExecuteFileInTransaction
		TransactionsNotFrozen
		MaximumNtStatus = 4294967295UI
	End Enum
End Namespace
