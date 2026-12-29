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
	/// VoiceOverContainerNode, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IVoiceOverContainerNode :
		IVoiceOverStructureNode
	{
		/// <summary>
		/// The type of VoiceOverContainerNode.Condition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVoiceOverValueConnection&gt;: 'VoiceOverValueConnection[]' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ConditionUnion(IList<IVoiceOverValueConnection>, IList<IDataContainer?>);

		/// <summary>
		/// The type of VoiceOverContainerNode.FalseRelationship, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVoiceOverStructureNode?&gt;: 'VoiceOverStructureNode[]' from Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union FalseRelationshipUnion(IList<IVoiceOverStructureNode?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of VoiceOverContainerNode.TrueRelationship, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVoiceOverStructureNode?&gt;: 'VoiceOverStructureNode[]' from Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union TrueRelationshipUnion(IList<IVoiceOverStructureNode?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of VoiceOverContainerNode.Interval, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVoiceOverIntervalNode?: 'VoiceOverIntervalNode' from Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union IntervalUnion(IVoiceOverIntervalNode?, IDataContainer?);

		/// <remarks>
		/// Condition: 'VoiceOverValueConnection[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ConditionUnion Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FalseRelationship: 'VoiceOverStructureNode[]' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		FalseRelationshipUnion FalseRelationship
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Intervals: 'VoiceOverIntervalNode[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IList<IVoiceOverIntervalNode?> Intervals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrueRelationship: 'VoiceOverStructureNode[]' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		TrueRelationshipUnion TrueRelationship
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Probability: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 100.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Probability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionMode: 'VoiceOverContainerConditionMode' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		VoiceOverContainerConditionMode ConditionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysResetInterval: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AlwaysResetInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interval: 'VoiceOverIntervalNode' in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IntervalUnion Interval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x863eb47d: 'VoiceOverStructureNode[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IVoiceOverStructureNode?> _field_0x863eb47d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbe961b7c: 'VoiceOverStructureNode[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IVoiceOverStructureNode?> _field_0xbe961b7c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrueRandom: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool TrueRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
