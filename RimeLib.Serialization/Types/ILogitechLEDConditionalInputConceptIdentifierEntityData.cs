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
	/// LogitechLEDConditionalInputConceptIdentifierEntityData, declared in Casablanca, Glacier, Kingston, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
	/// </remarks>
	public interface ILogitechLEDConditionalInputConceptIdentifierEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of LogitechLEDConditionalInputConceptIdentifierEntityData.InputConceptIdentifiers, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;InputConceptIdentifiers&gt;: 'InputConceptIdentifiers[]' from Casablanca.<br/>
		/// IList&lt;InputConceptIdentifier&gt;: 'InputConceptIdentifier[]' from Glacier, Kingston, Morrison.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from Walrus.<br/>
		/// </remarks>
		public union InputConceptIdentifiersUnion(IList<InputConceptIdentifiers>, IList<InputConceptIdentifier>, IList<int>);

		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers[]' in Casablanca, 'InputConceptIdentifier[]' in Glacier, Kingston, Morrison, 'Int32[]' in Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		InputConceptIdentifiersUnion InputConceptIdentifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionTrueColor: 'Vec3' in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Morrison, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Morrison, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 ConditionTrueColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionFalseColor: 'Vec3' in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Morrison, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Morrison, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 ConditionFalseColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Morrison, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorCondition: 'Boolean' in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Morrison, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		bool ColorCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
