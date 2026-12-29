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
	/// RuntimeRegion, declared in Beyond, Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IRuntimeRegion
	{
		/// <summary>
		/// The type of RuntimeRegion.MinPopulation, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Contact, Talladega.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union MinPopulationUnion(uint, int);

		/// <summary>
		/// The type of RuntimeRegion.IncreaseAmount, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Contact, Talladega.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union IncreaseAmountUnion(uint, int);

		/// <summary>
		/// The type of RuntimeRegion.MaxPopulation, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Contact, Talladega.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union MaxPopulationUnion(uint, int);

		/// <summary>
		/// The type of RuntimeRegion.PopulationChangeDelay, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Contact, Talladega.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union PopulationChangeDelayUnion(uint, int);

		/// <remarks>
		/// MinPopulation: 'UInt32' in Beyond, Contact, Talladega, 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		MinPopulationUnion MinPopulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledPropertyHash: 'Int32' in Beyond, Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		int EnabledPropertyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartingPopulationFraction: 'Float32' in Beyond, Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float StartingPopulationFraction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncreaseAmount: 'UInt32' in Beyond, Contact, Talladega, 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		IncreaseAmountUnion IncreaseAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionLinkHash: 'Int32' in Beyond, Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		int RegionLinkHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbabilityOfIncrease: 'Float32' in Beyond, Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float ProbabilityOfIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPopulation: 'UInt32' in Beyond, Contact, Talladega, 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		MaxPopulationUnion MaxPopulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PopulationChangeDelay: 'UInt32' in Beyond, Contact, Talladega, 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		PopulationChangeDelayUnion PopulationChangeDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowManualDecrement: 'Boolean' in Beyond, Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool AllowManualDecrement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAutoDecrement: 'Boolean' in Beyond, Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Talladega.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool AllowAutoDecrement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
