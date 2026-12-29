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
	/// MaterialRelationPropertyPair, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMaterialRelationPropertyPair
	{
		/// <summary>
		/// The type of MaterialRelationPropertyPair.PhysicsMaterialProperties, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPhysicsMaterialRelationPropertyData?&gt;: 'PhysicsMaterialRelationPropertyData[]' from Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union PhysicsMaterialPropertiesUnion(IList<IPhysicsMaterialRelationPropertyData?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of MaterialRelationPropertyPair.PhysicsPropertyProperties, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPhysicsPropertyRelationPropertyData?&gt;: 'PhysicsPropertyRelationPropertyData[]' from Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union PhysicsPropertyPropertiesUnion(IList<IPhysicsPropertyRelationPropertyData?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of MaterialRelationPropertyPair.PhysicsMaterialRelations, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xbddcc98f&gt;: '_type_0xbddcc98f[]' from Dingo_1.0.32.5.<br/>
		/// IList&lt;I_type_0xf3411c58&gt;: '_type_0xf3411c58[]' from Glacier.<br/>
		/// </remarks>
		public union PhysicsMaterialRelationsUnion(IList<I_type_0xbddcc98f>, IList<I_type_0xf3411c58>);

		/// <summary>
		/// The type of MaterialRelationPropertyPair.PhysicsPropertyRelations, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xbddcc98f&gt;: '_type_0xbddcc98f[]' from Dingo_1.0.32.5.<br/>
		/// IList&lt;I_type_0xf3411c58&gt;: '_type_0xf3411c58[]' from Glacier.<br/>
		/// </remarks>
		public union PhysicsPropertyRelationsUnion(IList<I_type_0xbddcc98f>, IList<I_type_0xf3411c58>);

		/// <remarks>
		/// PhysicsMaterialProperties: 'PhysicsMaterialRelationPropertyData[]' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PhysicsMaterialPropertiesUnion PhysicsMaterialProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsPropertyProperties: 'PhysicsPropertyRelationPropertyData[]' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PhysicsPropertyPropertiesUnion PhysicsPropertyProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd8d985eb: '_type_0x829a4de5[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0x829a4de5> _field_0xd8d985eb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5c0c90f0: '_type_0x829a4de5[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0x829a4de5> _field_0x5c0c90f0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsMaterialRelations: '_type_0xbddcc98f[]' in Dingo_1.0.32.5, '_type_0xf3411c58[]' in Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		PhysicsMaterialRelationsUnion PhysicsMaterialRelations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsPropertyRelations: '_type_0xbddcc98f[]' in Dingo_1.0.32.5, '_type_0xf3411c58[]' in Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		PhysicsPropertyRelationsUnion PhysicsPropertyRelations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
