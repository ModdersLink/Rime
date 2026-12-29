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
	/// CraniumAdjustmentLevelsRange, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumAdjustmentLevelsRange
	{
		/// <remarks>
		/// OutWhitePoint: 'CraniumOutWhitePointRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OutWhitePointMin: 0.01, OutWhitePointMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumOutWhitePointRange OutWhitePoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutBlackPoint: 'CraniumOutBlackPointRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OutBlackPointMin: 0.0, OutBlackPointMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumOutBlackPointRange OutBlackPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InBlackPoint: 'CraniumInBlackPointRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { InBlackPointMin: 0.0, InBlackPointMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumInBlackPointRange InBlackPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InWhitePoint: 'CraniumInWhitePointRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { InWhitePointMin: 0.0, InWhitePointMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumInWhitePointRange InWhitePoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InMidTone: 'CraniumInMidToneRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { InMidToneMin: 0.01, InMidToneMax: 16.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumInMidToneRange InMidTone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
