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
	/// AppearanceRigamateChannelsAsset, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IAppearanceRigamateChannelsAsset :
		IAsset
	{
		/// <summary>
		/// The type of AppearanceRigamateChannelsAsset.DofSetHash, which differs between games.
		/// </summary>
		/// <remarks>
		/// ulong: 'UInt64' from Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// uint: 'UInt32' from FC26, Madden26.<br/>
		/// </remarks>
		public union DofSetHashUnion(ulong, uint);

		/// <remarks>
		/// ParamKeys: 'ParamDbKeySerialized[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IParamDbKeySerialized> ParamKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofSetHash: 'UInt64' in Dingo, Dingo_1.0.32.5, Glacier, 'UInt32' in FC26, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		DofSetHashUnion DofSetHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialHash: 'UInt32[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<uint> MaterialHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotHash: 'UInt32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		uint SlotHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelCount: 'UInt32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		uint ChannelCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueEpsilon: 'Float32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.001 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		float ValueEpsilon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelsPerParam: 'UInt8' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		byte ChannelsPerParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
