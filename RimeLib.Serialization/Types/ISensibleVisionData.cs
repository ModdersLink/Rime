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
	/// SensibleVisionData, declared in Beyond, Contact, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ISensibleVisionData :
		ISensibleData
	{
		/// <summary>
		/// The type of SensibleVisionData.PositionsList, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ISensingPositionAdjustement?&gt;: 'SensingPositionAdjustement[]' from Beyond, Morrison.<br/>
		/// IList&lt;IVector3Provider?&gt;: 'Vector3Provider[]' from Glacier.<br/>
		/// </remarks>
		public union PositionsListUnion(IList<ISensingPositionAdjustement?>, IList<IVector3Provider?>);

		/// <remarks>
		/// PositionsList: 'SensingPositionAdjustement[]' in Beyond, Morrison, 'Vector3Provider[]' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		PositionsListUnion PositionsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalFOVMultiplier: 'Float32' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		float HorizontalFOVMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalFOVMultiplier: 'Float32' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		float VerticalFOVMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumDistanceMultiplier: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		new float MaximumDistanceMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
