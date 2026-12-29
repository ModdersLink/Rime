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
	/// HighlightData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IHighlightData
	{
		/// <summary>
		/// The type of HighlightData.FullscreenData, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x43b278e6: '_type_0x43b278e6' from Dingo.<br/>
		/// I_type_0xbe6d9b12: '_type_0xbe6d9b12' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union FullscreenDataUnion(I_type_0x43b278e6, I_type_0xbe6d9b12);

		/// <remarks>
		/// FullscreenData: '_type_0x43b278e6' in Dingo, '_type_0xbe6d9b12' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Message: "", Region: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		FullscreenDataUnion FullscreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TaskID: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string TaskID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeId: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string ChallengeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1ac00084: 'CString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x1ac00084
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfd759196: 'RimeAxisLayoutData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0xc2e489a0: 0.0, _field_0xc9922b3e: 0.0, _field_0xf2782ec9: 0.0, _field_0x007b1b63: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in Dingo.<br/>
		/// </remarks>
		IRimeAxisLayoutData _field_0xfd759196
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfba12fb8: 'RimeAxisLayoutData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0xc2e489a0: 0.0, _field_0xc9922b3e: 0.0, _field_0xf2782ec9: 0.0, _field_0x007b1b63: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in Dingo.<br/>
		/// </remarks>
		IRimeAxisLayoutData _field_0xfba12fb8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Highlight: 'HighlightType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		HighlightType Highlight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideLayout: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool OverrideLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotatingOnly: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool RotatingOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x19e20274: 'CString' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo_1.0.32.5.<br/>
		/// </remarks>
		string _field_0x19e20274
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc0683cbe: 'RimeAxisLayoutData' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { OffsetStart: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0, SizingPivot: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IRimeAxisLayoutData _field_0xc0683cbe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa07f972e: 'RimeAxisLayoutData' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { OffsetStart: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0, SizingPivot: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IRimeAxisLayoutData _field_0xa07f972e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
