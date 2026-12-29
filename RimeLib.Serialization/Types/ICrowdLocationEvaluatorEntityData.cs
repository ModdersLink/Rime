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
	/// CrowdLocationEvaluatorEntityData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICrowdLocationEvaluatorEntityData :
		IEntityData
	{
		/// <remarks>
		/// CrowdData: 'CrowdDataWrapper' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ICrowdDataWrapper? CrowdData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdMapType: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int CrowdMapType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectionOverride: 'CrowdSection' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: -1 in FC25, FC26.<br/>
		/// </remarks>
		CrowdSection SectionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomeAwayThresh: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.05 in FC25, FC26.<br/>
		/// </remarks>
		float HomeAwayThresh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreEmptySeats: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool IgnoreEmptySeats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FanPlacementSwapped: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool FanPlacementSwapped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomeAwayPercent: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.45 in Madden25, Madden26.<br/>
		/// </remarks>
		float HomeAwayPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeutralToHomePercent: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.3 in Madden25, Madden26.<br/>
		/// </remarks>
		float NeutralToHomePercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
