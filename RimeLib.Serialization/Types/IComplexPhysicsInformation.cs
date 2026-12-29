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
	/// ComplexPhysicsInformation, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IComplexPhysicsInformation :
		IDataContainer
	{
		/// <summary>
		/// The type of ComplexPhysicsInformation.PhysicsStates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;BeyondPhysicsState&gt;: 'BeyondPhysicsState[]' from Beyond.<br/>
		/// IList&lt;DylanPhysicsState&gt;: 'DylanPhysicsState[]' from Morrison.<br/>
		/// </remarks>
		public union PhysicsStatesUnion(IList<BeyondPhysicsState>, IList<DylanPhysicsState>);

		/// <remarks>
		/// PhysicsStates: 'BeyondPhysicsState[]' in Beyond, 'DylanPhysicsState[]' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		PhysicsStatesUnion PhysicsStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modified: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool Modified
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
