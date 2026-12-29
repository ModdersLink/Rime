///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ExpressionAotSettings, declared in Dingo.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo.<br/>
	/// </remarks>
	public interface IExpressionAotSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Esm: 'ExpressionAotEsmSettings' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { PhaseTraceOwner: "", TickOwnerFilter: "", TickSlotTraceOwner: "", TickSlotTraceInterval: 300, TickBranchStateEnable: true, WalkValidate: false, DispatchLog: false, TickProngsEnable: true, DispatchEnable: true, TickEnable: true, TransitionsEnable: true, TickTransitionsLog: false, WalkEnable: true, ProngDispatchEnable: true, TickTime: false } in Dingo.<br/>
		/// </remarks>
		IExpressionAotEsmSettings Esm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Diag: 'ExpressionAotDiagSettings' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { ValueTraceFilter: "", Census: 0, CensusSettleCalls: 20000, ValueTracePointers: false, ConstantTablesProbe: false } in Dingo.<br/>
		/// </remarks>
		IExpressionAotDiagSettings Diag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdFilter: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string IdFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphFilter: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string GraphFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Debugger: 'ExpressionAotDebuggerSettings' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { YieldTestFirstN: 0, YieldEnable: true, TickWhileAttached: false } in Dingo.<br/>
		/// </remarks>
		IExpressionAotDebuggerSettings Debugger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Eat: 'ExpressionAotEatSettings' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { ProngDispatchEnable: true, DispatchLog: false, DispatchEnable: true, WalkEnable: true, WalkValidate: false } in Dingo.<br/>
		/// </remarks>
		IExpressionAotEatSettings Eat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeContext: 'ExpressionAotRuntimeContextSettings' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { RunEnable: true, ShadowCompare: false } in Dingo.<br/>
		/// </remarks>
		IExpressionAotRuntimeContextSettings RuntimeContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogLookups: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool LogLookups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogSummary: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool LogSummary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
