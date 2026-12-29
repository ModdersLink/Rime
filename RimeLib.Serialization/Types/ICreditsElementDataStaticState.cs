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
	/// CreditsElementDataStaticState, declared in Excalibur, PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface ICreditsElementDataStaticState
	{
		/// <summary>
		/// The type of CreditsElementDataStaticState.VisibleEntryRangeHandle, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Excalibur.<br/>
		/// IRimeReverseHandle: 'RimeReverseHandle' from Roboto.<br/>
		/// </remarks>
		public union VisibleEntryRangeHandleUnion(ushort, IRimeReverseHandle);

		/// <remarks>
		/// MeanEntrySize: 'Vec2' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec2 MeanEntrySize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryCount: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int EntryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibleEntryRangeHandle: 'UInt16' in Excalibur, 'RimeReverseHandle' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, none in Roboto.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		VisibleEntryRangeHandleUnion VisibleEntryRangeHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Excalibur, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, PVZGW3, Roboto.<br/>
		/// Default: 0 in Excalibur, PVZGW3, Roboto.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayStateHandle: 'RimeReverseHandle' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IRimeReverseHandle DisplayStateHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToScrollUpInSecs: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 7.0 in Roboto.<br/>
		/// </remarks>
		float TimeToScrollUpInSecs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
