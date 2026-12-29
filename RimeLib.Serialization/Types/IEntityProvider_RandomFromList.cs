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
	/// EntityProvider_RandomFromList, declared in Beyond, Contact, DAI, Madden25, Madden26, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Madden25, Madden26, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IEntityProvider_RandomFromList :
		IEntityProvider
	{
		/// <remarks>
		/// Options: 'EntityProvider_RandomFromList_Option[]' in Beyond, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IEntityProvider_RandomFromList_Option> Options
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Generator: 'RandomNumberProvider' in Beyond, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Madden25, Madden26.<br/>
		/// </remarks>
		IRandomNumberProvider? Generator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CandidateEntities: 'EntityListProvider' in Contact, PVZGW3.<br/>
		/// Flags: none in Contact, PVZGW3.<br/>
		/// </remarks>
		IEntityListProvider? CandidateEntities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomSeed: 'Int32' in Contact, DAI, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in Contact, DAI, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int RandomSeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntityList: 'EntityListProvider' in DAI, PVZGW2.<br/>
		/// Flags: none in DAI, PVZGW2.<br/>
		/// </remarks>
		IEntityListProvider? EntityList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
