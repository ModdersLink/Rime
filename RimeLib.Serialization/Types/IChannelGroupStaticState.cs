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
	/// ChannelGroupStaticState, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IChannelGroupStaticState
	{
		/// <summary>
		/// The type of ChannelGroupStaticState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// ushort: 'UInt16' from FC26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(byte, ushort);

		/// <remarks>
		/// QuatToEulerItems: 'QuatToEulerItem[]' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IQuatToEulerItem> QuatToEulerItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatChannelNames: 'CString[]' in Beyond, Excalibur, FC26, Glacier, Kingston, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC26, Glacier, Kingston, Madden26, Talladega.<br/>
		/// </remarks>
		IList<string> FloatChannelNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuatChannelNames: 'CString[]' in Beyond, Excalibur, FC26, Glacier, Kingston, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC26, Glacier, Kingston, Madden26, Talladega.<br/>
		/// </remarks>
		IList<string> QuatChannelNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatableID: 'Int32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		int AnimatableID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega, 'UInt16' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuatChannelNameHashes: 'UInt64[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ulong> QuatChannelNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatChannelNameHashes: 'UInt64[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ulong> FloatChannelNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamateHandle: 'RigamateExpressionHandle' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IRigamateExpressionHandle RigamateHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformSpaceBasedChannelNameHashes: 'UInt64[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ulong> TransformSpaceBasedChannelNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TSHandle: 'TransformSpaceHandle' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ITransformSpaceHandle TSHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
