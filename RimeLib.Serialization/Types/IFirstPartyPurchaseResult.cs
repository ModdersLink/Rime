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
	/// FirstPartyPurchaseResult, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IFirstPartyPurchaseResult
	{
		/// <remarks>
		/// Error: 'DingoError' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Reason: "", _field_0x7edc7811: 0, ErrorID: "00000000-0000-0000-0000-000000000000", ErrorCode: 0 } in Dingo, { Reason: "", _field_0xa3188c67: 0, ErrorID: "00000000-0000-0000-0000-000000000000", ErrorCode: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoError Error
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransferValueSequenceKeys: 'UIRedeemerSequenceKey[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IUIRedeemerSequenceKey?> TransferValueSequenceKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x31fc8019: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x31fc8019
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8a593918: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x8a593918
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
