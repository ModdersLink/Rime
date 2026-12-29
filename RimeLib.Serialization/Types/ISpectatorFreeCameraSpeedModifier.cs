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
	/// SpectatorFreeCameraSpeedModifier, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Walrus, Blittable | ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface ISpectatorFreeCameraSpeedModifier
	{
		/// <summary>
		/// The type of SpectatorFreeCameraSpeedModifier.Concept, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Walrus.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Whiteshark.<br/>
		/// </remarks>
		public union ConceptUnion(int, InputConceptIdentifiers);

		/// <remarks>
		/// Concept: 'Int32' in Walrus, 'InputConceptIdentifiers' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		ConceptUnion Concept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveScale: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float MoveScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateScale: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float RotateScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
